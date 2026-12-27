using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;

internal record AiMessage(string Role,string Text);
internal record AiConfig(string Model,string Secret,decimal InputPrice=0,decimal OutputPrice=0);
internal record AiResult(string Text,long Input,long Output);
internal static class ProApi {
 static readonly HttpClient Client=new(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromMinutes(5)};
 internal static string Protect(string key)=>Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(key),null,DataProtectionScope.CurrentUser));
 internal static string Unprotect(string key)=>Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(key),null,DataProtectionScope.CurrentUser));
 internal static async Task<AiResult> Send(string provider,AiConfig cfg,IReadOnlyList<AiMessage> history,CancellationToken cancel){
  var key=Unprotect(cfg.Secret); var model=cfg.Model.Trim();
  if(string.IsNullOrWhiteSpace(key)||string.IsNullOrWhiteSpace(model))throw new InvalidOperationException("Uzupełnij klucz i model.");
  string url;object body;
  switch(provider){
   case "ChatGPT":
    url="https://api.openai.com/v1/chat/completions";
    body=new {model,messages=history.Select(m=>new {role=m.Role,content=m.Text}),max_completion_tokens=4096};break;
   case "Claude":
    url="https://api.anthropic.com/v1/messages";
    body=new {model,max_tokens=4096,messages=history.Select(m=>new {role=m.Role,content=m.Text})};break;
   case "Gemini":
    if(model.StartsWith("models/"))model=model[7..];
    if(!System.Text.RegularExpressions.Regex.IsMatch(model,@"^[A-Za-z0-9._-]+$"))throw new InvalidOperationException("Nieprawidłowa nazwa modelu Gemini.");
    url="https://generativelanguage.googleapis.com/v1beta/models/"+model+":generateContent";
    body=new {contents=history.Select(m=>new {role=m.Role=="assistant"?"model":"user",parts=new[]{new {text=m.Text}}}),generationConfig=new {maxOutputTokens=4096}};break;
   default:throw new InvalidOperationException("Nieznany dostawca.");
  }
  using var request=new HttpRequestMessage(HttpMethod.Post,url){Content=new StringContent(JsonSerializer.Serialize(body),Encoding.UTF8,"application/json")};
  if(provider=="ChatGPT")request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",key);
  else if(provider=="Claude"){request.Headers.Add("x-api-key",key);request.Headers.Add("anthropic-version","2023-06-01");}
  else request.Headers.Add("x-goog-api-key",key);
  using var response=await Client.SendAsync(request,cancel);
  if(!response.IsSuccessStatusCode)throw new InvalidOperationException("API HTTP "+(int)response.StatusCode+" — sprawdź klucz, model, uprawnienia oraz limit.");
  using var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancel));var root=doc.RootElement;
  string result;long input=0,output=0;
  static long Number(JsonElement e,string name)=>e.TryGetProperty(name,out var x)&&x.TryGetInt64(out long n)?n:0;
  static string Parts(JsonElement e)=>string.Join("\n",e.EnumerateArray().Where(b=>b.TryGetProperty("text",out _)).Select(b=>b.GetProperty("text").GetString()));
  switch(provider){
   case "ChatGPT":result=root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()??"";if(root.TryGetProperty("usage",out var u)){input=Number(u,"prompt_tokens");output=Number(u,"completion_tokens");}break;
   case "Claude":result=Parts(root.GetProperty("content"));if(root.TryGetProperty("usage",out var a)){input=Number(a,"input_tokens");output=Number(a,"output_tokens");}break;
   default:result=Parts(root.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts"));if(root.TryGetProperty("usageMetadata",out var g)){input=Number(g,"promptTokenCount");output=Number(g,"candidatesTokenCount")+Number(g,"thoughtsTokenCount");}break;
  }
  if(string.IsNullOrWhiteSpace(result))throw new InvalidOperationException("Dostawca nie zwrócił odpowiedzi tekstowej.");
  return new(result,input,output);
 }
}
