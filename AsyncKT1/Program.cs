using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Threading.Tasks;


//TASK 1
public class DownloadManager
{
    public async Task DownloadFilesAsync(string[] urls)
    {
        var tasks = new Task[urls.Length];
        for (int i = 0; i < urls.Length; i++)
        {
            tasks[i] = DownloadFileAsync(urls[i]);
        }
        await Task.WhenAll(tasks);
    }

    private async Task DownloadFileAsync(string url)
    {
        using (var client = new WebClient())
        {
            try
            {
                Uri fullUrl = new Uri(url);
                string filePath = fullUrl.LocalPath;
                string fileName = Path.GetFileName(filePath);

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    Console.WriteLine("Empty filepath");
                }

                Console.WriteLine($"Download has started: {fileName}");

                await client.DownloadFileTaskAsync(fullUrl, fileName);

                Console.WriteLine($"Download has ended: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while trying to download file {url}: {ex.Message}");
            }
        }
    }
}


//TASK 2
public class ArrayProcessor
{
    public void IncrementArrayElements(int[] array)
    {
        Parallel.For(0, array.Length, i =>
        {
            array[i]++;
        });
    }
}



//TASK 3
public class DataProcessor
{
    public void ProcessData(ConcurrentBag<int> data)
    {
        Parallel.ForEach(data, item => {
            data.Add(item * 2);
        });
    }
}


class Program
{
    static async Task Main()
    {
        var DownloadManager = new DownloadManager();
        var ArrayProcessor = new ArrayProcessor();
        var DataProcessor = new DataProcessor();
        int[] array = { 1, 2, 3, 4, 5 };
        ConcurrentBag<int> data = new ConcurrentBag<int>(new[] { 1, 2, 3, 4, 5 });
        string[] urls =
        {
            "https://kinpet.ru/upload/resize_cache/uf/732/sw1jrxjjepaa7czokzz3tttxrk9fymhn/976_766_1d083178cba05bb44c32142a386e8af27/60122783_0053_403F_AF62_6A12723B3EED.jpeg",
            "https://foni.papik.pro/uploads/posts/2024-10/foni-papik-pro-ude3-p-kartinki-malenkaya-sobachka-na-prozrachnom-2.png"
        };

        while (true)
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine("0. Exit \n1. Download files \n2. Async For \n3. Thread-safe collections");
            Console.WriteLine("-----------------------------");
            int task = int.Parse(Console.ReadLine());
            Console.WriteLine("-----------------------------");
            switch (task)
            {
                case 0:
                    return;
                case 1:
                    await DownloadManager.DownloadFilesAsync(urls);
                    continue;
                case 2:
                    Console.WriteLine("Array before incrementing: " + string.Join(", ", array));
                    ArrayProcessor.IncrementArrayElements(array);
                    Console.WriteLine("Array after incrementing: " + string.Join(", ", array));
                    continue;

                case 3:
                    DataProcessor.ProcessData(data);
                    foreach (var item in data)
                    {
                        Console.WriteLine(item);
                    }
                    continue;
            }
        }
    }
}