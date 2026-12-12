using UnityEngine.SceneManagement;

public static class CevapKontrolEdici
{
    public static int SoruNumarasi { get; private set; } = 1;

    public static string SoruMetniniGetir(out bool soruVar)
    {
        string soru;
        string cevap;
        soruVar = SoruBankasi.SoruGetir(
            DersSecimVerisi.SeciliDers,
            DersSecimVerisi.SeciliSinif,
            DersSecimVerisi.SeciliUnite,
            DersSecimVerisi.SeciliAltKonu,
            SoruNumarasi,
            out soru,
            out cevap);
        return soru;
    }

    public static bool CevabiKontrolEt(string girilenCevap, out bool cevapVar, out bool altKonuTamamlandi)
    {
        cevapVar = false;
        altKonuTamamlandi = false;

        string soru;
        string beklenenCevap;
        cevapVar = SoruBankasi.SoruGetir(
            DersSecimVerisi.SeciliDers,
            DersSecimVerisi.SeciliSinif,
            DersSecimVerisi.SeciliUnite,
            DersSecimVerisi.SeciliAltKonu,
            SoruNumarasi,
            out soru,
            out beklenenCevap);
        if (!cevapVar) return false;
        if (!CevaplariEsitMi(girilenCevap, beklenenCevap)) return false;

        if (SoruNumarasi < 3)
            SoruNumarasi++;
        else
        {
            SoruNumarasi = 1;
            altKonuTamamlandi = true;
        }

        return true;
    }

    public static void KonuyaBasla()
    {
        SoruNumarasi = 1;
    }

    public static void AnaMenuyeDon()
    {
        KonuyaBasla();
        DersSecimVerisi.AnaMenuyeDon();
        SceneManager.LoadScene("girisMenusu");
    }

    private static bool CevaplariEsitMi(string girilenCevap, string beklenenCevap)
    {
        return Duzenle(girilenCevap) == Duzenle(beklenenCevap);
    }

    private static string Duzenle(string cevap)
    {
        return (cevap ?? string.Empty).Trim().ToLowerInvariant()
            .Replace(" ", "").Replace("\u00a0", "").Replace(",", ".")
            .Replace("−", "-").Replace("–", "-");
    }
}
