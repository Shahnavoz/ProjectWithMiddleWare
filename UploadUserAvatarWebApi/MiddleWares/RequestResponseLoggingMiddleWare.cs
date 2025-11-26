using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace UploadUserAvatarWebApi.MiddleWares;

public class RequestResponseLoggingMiddleWare(RequestDelegate _next,ILogger<RequestResponseLoggingMiddleWare> _logger)
{

   public async Task Invoke(HttpContext context)
   {
       var start=DateTime.UtcNow;
       var ip=context.Connection.RemoteIpAddress.ToString();
       var method=context.Request.Method;
       var headers=context.Request.Headers.Accept.ToString();
       var path=context.Request.Path+context.Request.QueryString.Value;
       _logger.LogInformation($"RequestResponseLoggingMiddleWare {ip}:{method}:{path}");
       Console.WriteLine("Start Time:" + start);
       Console.WriteLine("Ip:" + ip);
       Console.WriteLine("Method:" + method);
       Console.WriteLine("Path:" + path);
       Console.WriteLine("Headers:" + headers);
      await _next(context);
       var duration=(DateTime.UtcNow - start).TotalMilliseconds;
       var status=context.Response.StatusCode;
       _logger.LogInformation(
           "Response: {StatusCode} -- {Duration} мс for {Method} {Path}",
           status, duration, method, path);
       Console.WriteLine("Duration Time:" + duration);
       Console.WriteLine("Status:" + status);
       var logLine=$"Start Time: {start} -- IP: {ip} -- Method: {method} -- Path: {path}\n" +
                   $"Duration Time: {duration} -- Status: {status}";
       var filePath=Path.Combine(Directory.GetCurrentDirectory(),"MiddleWares","Logs","MyLogFile.txt");
       //var filePath=Path.Combine(Directory.GetCurrentDirectory(),"MiddleWares","Logs","MyLogFile.txt");
       File.AppendAllText(filePath,logLine);
       
   }
}