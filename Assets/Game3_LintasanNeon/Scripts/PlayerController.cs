using UnityEngine;

namespace LintasanNeon
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Pengaturan Gerak & Lompat")]
        public float laneDistance = 2.5f;      // Jarak antar jalur (Kiri: -2.5, Tengah: 0, Kanan: 2.5)
        public float laneSwitchSpeed = 10f;    // Kecepatan transisi pindah jalur
        public float jumpForce = 7f;           // Kekuatan lompatan
        public float fallMultiplier = 2.5f;    // Mempercepat jatuh agar lompatan tidak melayang lama

        [Header("Referensi")]
        public GameManager gameManager;        // Hubungkan objek GameManager di Inspector

        private Rigidbody rb;
        private int currentLane = 1;           // 0 = Kiri, 1 = Tengah, 2 = Kanan
        private bool isGrounded = true;        // Mengecek apakah pemain menyentuh tanah

        // Dipanggil sekali saat game dimulai untuk mengambil komponen Rigidbody
        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        // Dipanggil setiap frame untuk membaca input pemain dan menggerakkan karakter
        void Update()
        {
            // Hentikan input jika game sedang berhenti (Main Menu atau Game Over)
            if (Time.timeScale == 0f) return;

            HandleLaneInput();
            MoveToTargetLane();
            HandleJump();
        }

        // Membaca input tombol A/Panah Kiri dan D/Panah Kanan untuk mengubah nomor jalur
        void HandleLaneInput()
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if (currentLane > 0)
                {
                    currentLane--;
                }
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                if (currentLane < 2)
                {
                    currentLane++;
                }
            }
        }

        // Menggerakkan pemain secara halus ke posisi X jalur tujuan menggunakan Lerp
        void MoveToTargetLane()
        {
            float targetX = 0f;

            if (currentLane == 0)
            {
                targetX = -laneDistance;
            }
            else if (currentLane == 1)
            {
                targetX = 0f;
            }
            else if (currentLane == 2)
            {
                targetX = laneDistance;
            }

            Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPosition, laneSwitchSpeed * Time.deltaTime);
        }

        // Membuat pemain melompat jika menekan Spasi dan sedang berada di tanah
        void HandleJump()
        {
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isGrounded = false;
            }
        }

        // Mempercepat gravitasi saat pemain mulai turun agar lompatan terasa responsif
        void FixedUpdate()
        {
            if (rb.velocity.y < 0f)
            {
                rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
            }
        }

        // Mendeteksi tabrakan fisik dengan Lantai (Ground) atau Rintangan (Obstacle)
        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                isGrounded = true;
            }
            else if (collision.gameObject.CompareTag("Obstacle"))
            {
                gameManager.TriggerGameOver();
            }
        }
    }
}
