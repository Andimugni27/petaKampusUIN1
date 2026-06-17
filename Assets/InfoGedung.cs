using UnityEngine;

public class InfoGedung : MonoBehaviour
{
    public string namaGedung;

    // [TextArea] membuat kolom teks di Inspector jadi lebar untuk ngetik panjang
    [TextArea(3, 10)]
    public string deskripsiGedung;
}