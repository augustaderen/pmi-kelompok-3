using UnityEngine;

namespace LintasanNeon
{
    public class ObstacleMover : MonoBehaviour
    {
        public float moveSpeed = 12f;   // Kecepatan rintangan mendekati pemain
        public float destroyZ = -10f;   // Batas sumbu Z di belakang pemain untuk menghapus objek

        // Dipanggil setiap frame untuk menggeser rintangan ke arah sumbu Z negatif
        void Update()
        {
            transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

            // Hancurkan rintangan jika sudah melewati batas belakang agar memori tidak penuh
            if (transform.position.z < destroyZ)
            {
                Destroy(gameObject);
            }
        }
    }
}
