using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class CovidConfig
{
    public string satuan_suhu { get; set; }
    public string batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public CovidConfig()
    {
        satuan_suhu = "celsius";
        batas_hari_demam = "14";
        pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
        pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";
    }

    public void loadConfig()
    {
        string json = File.ReadAllText("covid_config.json");
        var config = JsonSerializer.Deserialize<CovidConfig>(json);

        if (config.satuan_suhu != "CONFIG1") this.satuan_suhu = config.satuan_suhu;
        if (config.batas_hari_demam != "CONFIG2") this.batas_hari_demam = config.batas_hari_demam;
        if (config.pesan_ditolak != "CONFIG3") this.pesan_ditolak = config.pesan_ditolak;
        if (config.pesan_diterima != "CONFIG4") this.pesan_diterima = config.pesan_diterima;
    }
    public int GetBatasHari() => int.TryParse(batas_hari_demam, out int res) ? res : 14;

    public void UbahSatuan()
    {
        if (this.satuan_suhu == "celsius")
        {
            this.satuan_suhu = "fahrenheit";
        }
        else
        {
            this.satuan_suhu = "celsius";
        }
    }
}

public class Program
{
    public static void Main(String[] args)
    {
        CovidConfig config = new CovidConfig();
        config.loadConfig();

        config.UbahSatuan();

        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}\n= ");
        double suhu = double.Parse(Console.ReadLine());

        Console.Write($"Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam?\n= ");
        int hariDemam = int.Parse(Console.ReadLine());

        if (config.satuan_suhu == "celsius" && suhu >= 36.5 && suhu <= 37.5 && hariDemam <= config.GetBatasHari())
        {
            Console.WriteLine(config.pesan_diterima);
        }
        else if (config.satuan_suhu == "fahrenheit" && suhu >= 97.7 && suhu <= 99.5 && hariDemam <= config.GetBatasHari())
        {
            Console.WriteLine(config.pesan_diterima);
        }
        else
        {
            Console.WriteLine(config.pesan_ditolak);
        }
    }
}