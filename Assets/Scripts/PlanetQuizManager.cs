using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class PlanetQuizQuestion
{
    [TextArea(2, 4)]
    public string questionText;
    public string[] options = new string[4];
    [Range(0, 3)]
    [Tooltip("0 = Opsi A, 1 = Opsi B, 2 = Opsi C, 3 = Opsi D")]
    public int correctOptionIndex;
}

public class PlanetQuizManager : MonoBehaviour
{
    [Header("Referensi Kanvas & Panel")]
    public GameObject quizCanvas;
    public GameObject questionPanel;
    public GameObject resultPanel;
    [Tooltip("Masukkan ObjectiveHUDCanvas agar tersembunyi saat kuis berlangsung.")]
    public GameObject objectiveHUDCanvas;

    [Header("Pengaturan Pemicu Setelah Semua Planet Selesai")]
    [Tooltip("Total planet yang harus selesai diletakkan & ditutup kartunya (8 planet).")]
    public int requiredCompletedPlanets = 8;
    [Tooltip("Jeda waktu (detik) setelah kartu data planet ke-8 ditutup sebelum kuis muncul.")]
    public float delayAfterLastCardClosed = 5f;

    [Header("Pengaturan Variasi Kuis")]
    [Tooltip("Jumlah soal yang ditampilkan dalam satu sesi kuis.")]
    public int questionsPerSession = 8;
    [Tooltip("Acak pemilihan soal dari bank soal setiap kali kuis dimulai.")]
    public bool shuffleQuestions = true;
    [Tooltip("Acak urutan pilihan A, B, C, D pada setiap pertanyaan.")]
    public bool shuffleOptions = true;

    [Header("Komponen Panel Pertanyaan")]
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI feedbackText;
    public Button[] optionButtons = new Button[4];
    public TextMeshProUGUI[] optionTexts = new TextMeshProUGUI[4];

    [Header("Komponen Panel Hasil & Reward Kristal")]
    public TextMeshProUGUI congratsText;
    public TextMeshProUGUI scoreSummaryText;
    public Transform cosmicCrystal;
    public float crystalRotateSpeed = 55f;

    [Header("Warna Tombol Jawaban")]
    public Color defaultButtonColor = new Color(0.14f, 0.22f, 0.36f, 0.95f);
    public Color correctButtonColor = new Color(0.12f, 0.72f, 0.42f, 1f);
    public Color wrongButtonColor = new Color(0.82f, 0.22f, 0.22f, 1f);

    [Header("Audio Feedback (Opsional)")]
    public AudioSource correctSound;
    public AudioSource wrongSound;
    public AudioSource rewardSound;

    [Header("Bank Soal Fakta Astronomi (Kosongkan agar memuat 40 soal bawaan)")]
    public List<PlanetQuizQuestion> questions = new List<PlanetQuizQuestion>();

    private List<PlanetQuizQuestion> activeSessionQuestions = new List<PlanetQuizQuestion>();
    private List<int> remainingQuestionPoolIndices = new List<int>();
    private int currentQuestionIndex = 0;
    private int correctCount = 0;
    private int closedPlanetCardsCount = 0;
    private bool canAnswer = false;
    private bool quizStarted = false;

    void Awake()
    {
        if (questions == null || questions.Count == 0)
        {
            LoadAstronomyFactQuestions();
        }
    }

    void Start()
    {
        closedPlanetCardsCount = 0;
        quizStarted = false;

        if (quizCanvas != null)
        {
            quizCanvas.SetActive(false);
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int choiceIndex = i;
            if (optionButtons[i] != null)
            {
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => SubmitAnswer(choiceIndex));
            }
        }
    }

    void Update()
    {
        if (resultPanel != null && resultPanel.activeSelf && cosmicCrystal != null)
        {
            cosmicCrystal.Rotate(Vector3.up, crystalRotateSpeed * Time.deltaTime, Space.Self);
        }
    }

    [ContextMenu("Muat 40 Soal Bawaan")]
    public void LoadAstronomyFactQuestions()
    {
        questions = new List<PlanetQuizQuestion>
        {
            // ================= 1-5: DATA MATAHARI =================
            new PlanetQuizQuestion
            {
                questionText = "Berapa persen porsi massa Matahari dibandingkan total massa seluruh tata surya?",
                options = new[] { "99,8%", "73%", "89%", "50%" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Apa klasifikasi jenis bintang yang dimiliki oleh Matahari kita?",
                options = new[] { "Bintang Katai Kuning / Tipe-G", "Bintang Raksasa Merah / Tipe-M", "Bintang Katai Putih / Tipe-A", "Bintang Raksasa Biru / Tipe-O" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah perkiraan suhu bagian inti serta jari-jari (radius) Matahari?",
                options = new[] { "Inti ~15 juta °C dan radius 696.340 km", "Inti ~5.500 °C dan radius 69.911 km", "Inti ~465 °C dan radius 6.371 km", "Inti ~1,5 juta °C dan radius 24.622 km" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah kekuatan gravitasi Matahari jika dibandingkan dengan gravitasi Bumi?",
                options = new[] { "274 m/s² (28× Bumi)", "24,79 m/s² (2,53× Bumi)", "10,44 m/s² (1,06× Bumi)", "9,8 m/s² (1× Bumi)" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Proses apakah yang terjadi pada Matahari untuk memancarkan cahaya dan panas?",
                options = new[] { "Fusi nuklir", "Efek rumah kaca", "Rotasi retrograde", "Badai antisiklon" },
                correctOptionIndex = 0
            },

            // ================= 6-10: DATA MERKURIUS =================
            new PlanetQuizQuestion
            {
                questionText = "Planet manakah yang berukuran paling kecil di tata surya dengan radius 2.439 km?",
                options = new[] { "Merkurius", "Mars", "Venus", "Neptunus" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Mengapa satu hari surya di Merkurius (176 hari Bumi) lebih lama dari satu tahunnya?",
                options = new[] { "Periode orbitnya hanya 88 hari sedangkan rotasinya 58,6 hari", "Karena jaraknya mencapai 30 SA dari Matahari", "Karena memiliki 146 satelit alami di sekitarnya", "Karena arah rotasinya terbalik selama 243 hari" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah suhu permukaan Merkurius pada saat siang dan malam hari?",
                options = new[] { "430 °C (siang) dan -180 °C (malam)", "~465 °C (siang) dan ~15 °C (malam)", "~ -65 °C (siang) dan ~ -200 °C (malam)", "250 °C (siang) dan -110 °C (malam)" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah jarak rata-rata Merkurius dari Matahari dan jumlah satelit alaminya?",
                options = new[] { "57,9 juta km (0,39 SA) dan 0 bulan", "108,2 juta km (0,72 SA) dan 1 bulan", "149,6 juta km (1 SA) dan 0 bulan", "227,9 juta km (1,52 SA) dan 2 bulan" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Bagaimana kondisi permukaan dan lapisan atmosfer luar planet Merkurius?",
                options = new[] { "Penuh kawah mirip Bulan dengan eksosfer sangat tipis", "Tertutup awan karbon dioksida tebal beracun", "Didominasi lautan air cair dan gas nitrogen", "Dipenuhi badai gas metana berwarna biru pucat" },
                correctOptionIndex = 0
            },

            // ================= 11-15: DATA VENUS =================
            new PlanetQuizQuestion
            {
                questionText = "Planet manakah yang sering disebut 'kembaran Bumi' karena ukurannya mirip (radius 6.051 km)?",
                options = new[] { "Venus", "Mars", "Merkurius", "Uranus" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah suhu rata-rata Venus yang mampu melumerkan timah akibat efek rumah kaca ekstrem?",
                options = new[] { "~465 °C", "430 °C", "~15 °C", "~ -65 °C" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Mengapa Matahari terbit dari barat dan terbenam di timur di planet Venus?",
                options = new[] { "Karena arah rotasinya terbalik (mundur/retrograde) selama 243 hari", "Karena periode orbitnya hanya 88 hari", "Karena kemiringan sumbunya mencapai 97,7 derajat", "Karena gravitasinya 2,53× lebih besar dari Bumi" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah periode orbit Venus mengelilingi Matahari dan jumlah satelit alaminya?",
                options = new[] { "225 hari dan 0 bulan", "88 hari dan 0 bulan", "365,25 hari dan 1 bulan", "687 hari dan 2 bulan" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Gas apakah yang mendominasi atmosfer beracun tebal di planet Venus?",
                options = new[] { "Karbon dioksida (~96,5%)", "Nitrogen (78%)", "Hidrogen (~89%)", "Hidrogen (80%) dan Helium (19%)" },
                correctOptionIndex = 0
            },

            // ================= 16-19: DATA BUMI =================
            new PlanetQuizQuestion
            {
                questionText = "Apa keistimewaan wujud air di planet Bumi dibandingkan seluruh planet lain?",
                options = new[] { "Satu-satunya planet di mana air eksis dalam wujud padat, cair, dan gas sekaligus", "Satu-satunya planet yang memiliki cincin es dari miliaran pecahan", "Air hanya ditemukan dalam bentuk uap di eksosfer tipis", "Seluruh permukaannya tertutup es metana padat" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah komposisi dua gas utama penyusun atmosfer planet Bumi?",
                options = new[] { "Nitrogen (78%) dan Oksigen (21%)", "Karbon dioksida (95%) dan Nitrogen", "Hidrogen (~89%) dan Helium (~10%)", "Hidrogen (83%) dan Helium (15%)" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah jarak rata-rata Bumi dari Matahari (1 SA) dan suhu rata-rata permukaannya?",
                options = new[] { "149,6 juta km dan ~15 °C", "108,2 juta km dan ~465 °C", "227,9 juta km dan ~ -65 °C", "57,9 juta km dan 430 °C" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah radius, periode rotasi, dan periode orbit planet Bumi?",
                options = new[] { "Radius 6.371 km, rotasi 23,9 jam, orbit 365,25 hari", "Radius 6.051 km, rotasi 243 hari, orbit 225 hari", "Radius 3.389 km, rotasi 24,6 jam, orbit 687 hari", "Radius 2.439 km, rotasi 58,6 hari, orbit 88 hari" },
                correctOptionIndex = 0
            },

            // ================= 20-23: DATA MARS =================
            new PlanetQuizQuestion
            {
                questionText = "Apa nama gunung berapi tertinggi di tata surya yang ada di Mars (3 kali lipat Gunung Everest)?",
                options = new[] { "Olympus Mons", "Bintik Merah Raksasa", "Mauna Kea", "Mons Huygens" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Apa nama dua satelit alami (bulan) yang mengorbit planet Mars?",
                options = new[] { "Phobos dan Deimos", "Titan dan Enceladus", "Io dan Europa", "Triton dan Miranda" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah periode rotasi (1 Sol) dan periode orbit planet Mars?",
                options = new[] { "Rotasi 24,6 jam dan orbit 687 hari", "Rotasi 23,9 jam dan orbit 365,25 hari", "Rotasi 9,9 jam dan orbit 11,8 tahun", "Rotasi 10,7 jam dan orbit 29,4 tahun" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah suhu rata-rata Mars serta gas utama penyusun atmosfernya?",
                options = new[] { "~ -65 °C dengan atmosfer Karbon dioksida (95%)", "~15 °C dengan atmosfer Nitrogen (78%)", "~465 °C dengan atmosfer Karbon dioksida (~96,5%)", "~ -140 °C dengan atmosfer Hidrogen (~96%)" },
                correctOptionIndex = 0
            },

            // ================= 24-28: DATA JUPITER =================
            new PlanetQuizQuestion
            {
                questionText = "Apa nama badai raksasa di Jupiter yang lebih besar dari Bumi dan berkecamuk ratusan tahun?",
                options = new[] { "Bintik Merah Raksasa", "Bintik Gelap Besar", "Badai Sol", "Perhiasan Tata Surya" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Bagaimana peran gravitasi Jupiter yang luar biasa besar (24,79 m/s²) bagi planet Bumi?",
                options = new[] { "Melindungi Bumi dengan menarik asteroid dan komet", "Menjaga air di Bumi tetap dalam tiga wujud sekaligus", "Membuat Matahari terbit dari arah barat di Bumi", "Mempercepat periode revolusi Bumi menjadi 88 hari" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah radius planet Jupiter sebagai planet terbesar di tata surya?",
                options = new[] { "69.911 km", "58.232 km", "25.362 km", "696.340 km" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah periode rotasi Jupiter (tercepat) dan periode orbitnya mengelilingi Matahari?",
                options = new[] { "Rotasi 9,9 jam dan orbit 11,8 tahun", "Rotasi 10,7 jam dan orbit 29,4 tahun", "Rotasi 17,2 jam dan orbit 84 tahun", "Rotasi 16,1 jam dan orbit 165 tahun" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapa jumlah bulan terkonfirmasi milik Jupiter dan komposisi utama atmosfernya?",
                options = new[] { "95 bulan, atmosfer Hidrogen (~89%) & Helium (~10%)", "146 bulan, atmosfer Hidrogen (~96%) & Helium (~3%)", "28 bulan, atmosfer Hidrogen (83%) & Helium (15%)", "16 bulan, atmosfer Hidrogen (80%) & Helium (19%)" },
                correctOptionIndex = 0
            },

            // ================= 29-32: DATA SATURNUS =================
            new PlanetQuizQuestion
            {
                questionText = "Mengapa Saturnus akan mengapung jika ada bak air raksasa di ruang angkasa?",
                options = new[] { "Karena merupakan planet dengan kepadatan paling rendah", "Karena gravitasinya lebih kecil dari Merkurius", "Karena tidak memiliki inti maupun atmosfer gas", "Karena seluruh tubuhnya terbuat dari gas oksigen" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Planet manakah yang dijuluki 'Perhiasan Tata Surya' karena sistem cincin terang dari debu, batu, dan pecahan es?",
                options = new[] { "Saturnus", "Uranus", "Jupiter", "Neptunus" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapa jumlah bulan terkonfirmasi yang dimiliki oleh planet Saturnus?",
                options = new[] { "146 bulan", "95 bulan", "28 bulan", "16 bulan" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah jarak Saturnus dari Matahari dan periode orbitnya?",
                options = new[] { "1,43 miliar km (9,5 SA) dan orbit 29,4 tahun", "778,5 juta km (5,2 SA) dan orbit 11,8 tahun", "2,87 miliar km (19,2 SA) dan orbit 84 tahun", "4,5 miliar km (30 SA) dan orbit 165 tahun" },
                correctOptionIndex = 0
            },

            // ================= 33-36: DATA URANUS =================
            new PlanetQuizQuestion
            {
                questionText = "Berapakah kemiringan sumbu ekstrem Uranus yang membuatnya seolah 'menggelinding' di orbitnya?",
                options = new[] { "97,7 derajat", "23,5 derajat", "180 derajat", "45,2 derajat" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Planet manakah yang menjadi planet pertama yang ditemukan menggunakan teleskop modern?",
                options = new[] { "Uranus", "Neptunus", "Saturnus", "Mars" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Kandungan gas apakah di awan luar Uranus yang menghasilkan tampilan warna cyan / biru pucat?",
                options = new[] { "Gas metana", "Karbon dioksida", "Gas oksigen", "Uap air" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah periode orbit, periode rotasi, dan jumlah bulan terkonfirmasi milik Uranus?",
                options = new[] { "Orbit 84 tahun, rotasi 17,2 jam (retrograde), 28 bulan", "Orbit 165 tahun, rotasi 16,1 jam, 16 bulan", "Orbit 29,4 tahun, rotasi 10,7 jam, 146 bulan", "Orbit 11,8 tahun, rotasi 9,9 jam, 95 bulan" },
                correctOptionIndex = 0
            },

            // ================= 37-40: DATA NEPTUNUS =================
            new PlanetQuizQuestion
            {
                questionText = "Bagaimana keberadaan Neptunus pertama kali ditemukan sebelum akhirnya diamati lewat teleskop?",
                options = new[] { "Melalui prediksi matematika", "Melalui pendaratan wahana antariksa", "Melalui pengamatan mata telanjang", "Melalui gerhana Matahari total" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah kecepatan badai di Neptunus yang menjadikannya planet paling berangin di tata surya?",
                options = new[] { "Melebihi 2.000 km/jam", "Sekitar 500 km/jam", "Maksimal 120 km/jam", "Tepat 1.000 km/jam" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah jarak Neptunus dari Matahari (planet terjauh) dan periode orbitnya?",
                options = new[] { "4,5 miliar km (30 SA) dan orbit 165 tahun", "2,87 miliar km (19,2 SA) dan orbit 84 tahun", "1,43 miliar km (9,5 SA) dan orbit 29,4 tahun", "778,5 juta km (5,2 SA) dan orbit 11,8 tahun" },
                correctOptionIndex = 0
            },
            new PlanetQuizQuestion
            {
                questionText = "Berapakah suhu awan atas, radius, dan jumlah bulan terkonfirmasi milik Neptunus?",
                options = new[] { "Suhu ~ -200 °C, radius 24.622 km, 16 bulan", "Suhu ~ -195 °C, radius 25.362 km, 28 bulan", "Suhu ~ -140 °C, radius 58.232 km, 146 bulan", "Suhu ~ -110 °C, radius 69.911 km, 95 bulan" },
                correctOptionIndex = 0
            }
        };
    }

    // Dipanggil setiap kali tombol OK pada kartu Data Planet ditutup
    public void NotifyPlanetCardClosed()
    {
        if (quizStarted) return;

        closedPlanetCardsCount++;
        Debug.Log($"[PlanetQuizManager] Kartu data planet ditutup: {closedPlanetCardsCount}/{requiredCompletedPlanets}");

        if (closedPlanetCardsCount >= requiredCompletedPlanets)
        {
            StartQuizWithDelay(delayAfterLastCardClosed);
        }
    }

    // Dipertahankan untuk kompatibilitas jika masih terpanggil dari skrip lain,
    // namun hanya memulai timer jika semua kartu planet sudah ditutup
    public void StartQuizWithDelay(float delaySeconds)
    {
        if (quizStarted) return;
        if (closedPlanetCardsCount < requiredCompletedPlanets) return;

        quizStarted = true;
        StartCoroutine(DelayedStartRoutine(delaySeconds));
    }

    private IEnumerator DelayedStartRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartQuiz();
    }

    public void StartQuiz()
    {
        BuildRandomizedSessionQuestions();

        currentQuestionIndex = 0;
        correctCount = 0;
        canAnswer = false;

        if (objectiveHUDCanvas != null) objectiveHUDCanvas.SetActive(false);
        if (quizCanvas != null) quizCanvas.SetActive(true);
        if (questionPanel != null) questionPanel.SetActive(true);
        if (resultPanel != null) resultPanel.SetActive(false);

        ShowQuestion();
    }

    private void BuildRandomizedSessionQuestions()
    {
        if (questions == null || questions.Count == 0)
        {
            LoadAstronomyFactQuestions();
        }

        if (remainingQuestionPoolIndices.Count < questionsPerSession)
        {
            remainingQuestionPoolIndices.Clear();
            for (int i = 0; i < questions.Count; i++)
            {
                remainingQuestionPoolIndices.Add(i);
            }

            if (shuffleQuestions)
            {
                for (int i = remainingQuestionPoolIndices.Count - 1; i > 0; i--)
                {
                    int randomIndex = Random.Range(0, i + 1);
                    int temp = remainingQuestionPoolIndices[i];
                    remainingQuestionPoolIndices[i] = remainingQuestionPoolIndices[randomIndex];
                    remainingQuestionPoolIndices[randomIndex] = temp;
                }
            }
        }

        int countToTake = Mathf.Min(questionsPerSession, remainingQuestionPoolIndices.Count);
        activeSessionQuestions.Clear();

        for (int i = 0; i < countToTake; i++)
        {
            int pickedQuestionIndex = remainingQuestionPoolIndices[0];
            remainingQuestionPoolIndices.RemoveAt(0);

            PlanetQuizQuestion source = questions[pickedQuestionIndex];
            PlanetQuizQuestion cloned = new PlanetQuizQuestion
            {
                questionText = source.questionText,
                options = (string[])source.options.Clone(),
                correctOptionIndex = source.correctOptionIndex
            };

            if (shuffleOptions && cloned.options.Length == 4)
            {
                string correctAnswerText = cloned.options[cloned.correctOptionIndex];

                for (int j = cloned.options.Length - 1; j > 0; j--)
                {
                    int randOpt = Random.Range(0, j + 1);
                    string optTemp = cloned.options[j];
                    cloned.options[j] = cloned.options[randOpt];
                    cloned.options[randOpt] = optTemp;
                }

                for (int j = 0; j < cloned.options.Length; j++)
                {
                    if (cloned.options[j] == correctAnswerText)
                    {
                        cloned.correctOptionIndex = j;
                        break;
                    }
                }
            }

            activeSessionQuestions.Add(cloned);
        }
    }

    private void ShowQuestion()
    {
        canAnswer = true;
        PlanetQuizQuestion current = activeSessionQuestions[currentQuestionIndex];

        if (progressText != null)
            progressText.text = $"PERTANYAAN {currentQuestionIndex + 1} / {activeSessionQuestions.Count}";

        if (questionText != null)
            questionText.text = current.questionText;

        if (feedbackText != null)
            feedbackText.text = "";

        string[] labels = { "A. ", "B. ", "C. ", "D. " };

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] != null)
            {
                optionButtons[i].interactable = true;
                Image img = optionButtons[i].GetComponent<Image>();
                if (img != null) img.color = defaultButtonColor;
            }

            if (optionTexts[i] != null && i < current.options.Length)
            {
                optionTexts[i].text = labels[i] + current.options[i];
            }
        }
    }

    public void SubmitAnswer(int selectedIndex)
    {
        if (!canAnswer) return;
        canAnswer = false;

        PlanetQuizQuestion current = activeSessionQuestions[currentQuestionIndex];
        bool isCorrect = (selectedIndex == current.correctOptionIndex);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] != null) optionButtons[i].interactable = false;
        }

        if (isCorrect)
        {
            correctCount++;
            if (correctSound != null) correctSound.Play();
            if (feedbackText != null)
            {
                feedbackText.text = "BENAR! Jawaban tepat.";
                feedbackText.color = Color.green;
            }
            HighlightButton(selectedIndex, correctButtonColor);
        }
        else
        {
            if (wrongSound != null) wrongSound.Play();
            if (feedbackText != null)
            {
                feedbackText.text = "KURANG TEPAT! Perhatikan jawaban hijau.";
                feedbackText.color = new Color(1f, 0.45f, 0.45f);
            }
            HighlightButton(selectedIndex, wrongButtonColor);
            HighlightButton(current.correctOptionIndex, correctButtonColor);
        }

        StartCoroutine(AdvanceQuestionRoutine());
    }

    private void HighlightButton(int index, Color targetColor)
    {
        if (index >= 0 && index < optionButtons.Length && optionButtons[index] != null)
        {
            Image img = optionButtons[index].GetComponent<Image>();
            if (img != null) img.color = targetColor;
        }
    }

    private IEnumerator AdvanceQuestionRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        currentQuestionIndex++;
        if (currentQuestionIndex < activeSessionQuestions.Count)
        {
            ShowQuestion();
        }
        else
        {
            ShowRewardResult();
        }
    }

    private void ShowRewardResult()
    {
        if (questionPanel != null) questionPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);

        if (rewardSound != null) rewardSound.Play();

        int totalQuestions = activeSessionQuestions.Count;
        int finalScore = Mathf.RoundToInt(((float)correctCount / totalQuestions) * 100f);
        string crystalRank = finalScore >= 80 ? "Kristal Energi Kosmik Utama" :
                             finalScore >= 50 ? "Kristal Energi Kosmik Madya" :
                                                "Kristal Energi Kosmik Pemula";

        if (congratsText != null)
            congratsText.text = $"SELAMAT!\nAnda Mendapatkan {crystalRank}";

        if (scoreSummaryText != null)
            scoreSummaryText.text = $"Skor Akhir: {finalScore} / 100\nKetepatan Jawaban: {correctCount} dari {totalQuestions} Benar";
    }

    public void RetryQuizOnly()
    {
        StartQuiz();
    }

    public void RestartPlanetShiftGameplay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Planet Shift", LoadSceneMode.Single);
    }

    public void ResetSessionToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu Utama", LoadSceneMode.Single);
    }
}