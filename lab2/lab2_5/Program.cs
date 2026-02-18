using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Collections.Generic;
using HtmlAgilityPack;

class Program
{
    static List<string> imageUrls = new List<string>();
    static string folder = "Images";

    static Semaphore semaphore = new Semaphore(5, 5);

    static void Main()
    {
        Console.Write("Введіть URL сайта: ");
        string url = Console.ReadLine();

        Directory.CreateDirectory(folder);

        HtmlWeb web = new HtmlWeb();
        HtmlDocument doc = web.Load(url);

        var images = doc.DocumentNode.SelectNodes("//img");
        if (images == null)
        {
            Console.WriteLine("Зображень не знайдено");
            return;
        }

        foreach (var img in images)
        {
            string src = img.GetAttributeValue("src", null);
            if (!string.IsNullOrEmpty(src))
            {
                Uri baseUri = new Uri(url);
                Uri imageUri = new Uri(baseUri, src);
                imageUrls.Add(imageUri.ToString());
            }
        }

        Console.WriteLine("Знайдено зображень: " + imageUrls.Count);

        List<Thread> threads = new List<Thread>();

        for (int i = 0; i < imageUrls.Count; i++)
        {
            int id = i;
            Thread t = new Thread(() => DownloadImage(id));
            threads.Add(t);
            t.Start();
        }

        foreach (var t in threads)
            t.Join();

        Console.WriteLine("\nВсі зображення завантажено у папку: " + Path.GetFullPath(folder));
       
        Console.ReadKey();
    }

    static void DownloadImage(int id)
    {
        string url = imageUrls[id];

        semaphore.WaitOne();

        try
        {
            using (WebClient wc = new WebClient())
            {
                string filePath = Path.Combine(folder, "img" + id + ".jpg");
                wc.DownloadFile(url, filePath);
                Console.WriteLine("Завантажено: " + filePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка завантаження: " + url + " - " + ex.Message);
        }
        finally
        {
            semaphore.Release();
        }
    }
}
