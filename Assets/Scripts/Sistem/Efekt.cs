using UnityEngine;

public static class Efekt
{
    public static void Kabarcik(Vector3 yer) => Olustur(OyunVerisi.I.kabarcikPatlamasi, yer);
    public static void Parilti(Vector3 yer) => Olustur(OyunVerisi.I.parilti, yer);
    public static void Duman(Vector3 yer) => Olustur(OyunVerisi.I.duman, yer);

    // Parçacık prefablarının Stop Action değeri Destroy, kendilerini siliyorlar.
    static void Olustur(ParticleSystem prefab, Vector3 yer) => Object.Instantiate(prefab, yer, Quaternion.identity);

    public static void Yazi(Vector3 yer, string metin, Color renk, float boyut = 1f)
    {
        Object.Instantiate(OyunVerisi.I.yuzenYazi, yer, Quaternion.identity).Ayarla(metin, renk, boyut);
    }
}
