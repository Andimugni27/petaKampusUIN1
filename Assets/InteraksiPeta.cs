using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class InteraksiPeta : MonoBehaviour
{
    public Camera arCamera;
    public GameObject panelUI;
    public TextMeshProUGUI teksJudulUI;
    public TextMeshProUGUI teksDeskripsiUI;

    void Update()
    {
        // Mendeteksi sentuhan jari (di HP) atau klik mouse (di PC) pada frame ini
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 posisiSentuh = Pointer.current.position.ReadValue();
            Ray ray = arCamera.ScreenPointToRay(posisiSentuh);
            RaycastHit hit;

            // Jika sentuhan mengenai sebuah objek 3D yang memiliki Collider
            if (Physics.Raycast(ray, out hit))
            {
                // Coba ambil komponen "InfoGedung" dari objek yang disentuh
                InfoGedung dataGedung = hit.collider.GetComponent<InfoGedung>();

                // Jika objek tersebut ternyata punya data InfoGedung, tampilkan UI!
                if (dataGedung != null)
                {
                    teksJudulUI.text = dataGedung.namaGedung;
                    teksDeskripsiUI.text = dataGedung.deskripsiGedung;
                    panelUI.SetActive(true);
                }
            }
        }
    }

    // Fungsi ini dipanggil khusus untuk menyembunyikan panel (Tombol Keluar)
    public void TutupPanelInformasi()
    {
        panelUI.SetActive(false);
    }
}