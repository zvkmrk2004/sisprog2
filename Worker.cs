using System.Net;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
public class Worker
{

    public Worker()
    {
    }

    public async Task ProcessAsync(HttpListenerContext context)
    {
        try
        {
            string file = context.Request.RawUrl?.TrimStart('/') ?? "";

            if (string.IsNullOrEmpty(file))
            {

                Logger.Log($"Fajl nije pronađen: {file}");
                string respStr = "<html><body><h1>Error 400: Bad Request!</h1><form id=\"forma\"><input type=\"text\" id=\"unos\" placeholder=\"ime slike\"><button id=\"search\">pretraga</button></form></body><script>document.getElementById('forma').onsubmit = (e) => { e.preventDefault(); const val = document.getElementById('unos').value; if (val) { window.location.href = '/' + encodeURIComponent(val); }};</script></html>";
                context.Response.ContentType = "text/html";
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                byte[] buff = Encoding.UTF8.GetBytes(respStr);
                context.Response.ContentLength64 = buff.Length;
                context.Response.OutputStream.Write(buff, 0, buff.Length);
                context.Response.OutputStream.Close();
                context.Response.Close();
                return;
            }

            var imageTask = Program.cache.GetOrAddAsync(file, () => Slika.ObradiAsync(file));

            _ = imageTask.ContinueWith(t =>
        {
            if (!t.IsFaulted)
            {
                Logger.Log($"Prerada zahteva uspešno završena: {file}");
            }
        });

            byte[] data = await imageTask;

            context.Response.ContentType = "image/png";
            context.Response.ContentLength64 = data.Length;

            await context.Response.OutputStream.WriteAsync(data, 0, data.Length);

            context.Response.OutputStream.Close();
            context.Response.Close();

            Program.cache.PrintCache();
        }
        catch (Exception ex)
        {
            Logger.Log(
                $"GREŠKA: {ex.Message}");

            try
            {
                context.Response.StatusCode = 500;
                context.Response.Close();
            }
            catch
            {
            }
        }
    }
}
