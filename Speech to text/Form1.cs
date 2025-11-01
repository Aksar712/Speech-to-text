using System;
using System.Windows.Forms;
using System.Speech.Recognition;

namespace Speech_to_text 
{
    public partial class Form1 : Form
    {

        private SpeechRecognitionEngine _recognizer;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _recognizer = new SpeechRecognitionEngine();

                _recognizer.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(recognizer_SpeechRecognized);
                _recognizer.SpeechHypothesized += new EventHandler<SpeechHypothesizedEventArgs>(recognizer_SpeechHypothesized);
                _recognizer.SpeechRecognitionRejected += new EventHandler<SpeechRecognitionRejectedEventArgs>(recognizer_SpeechRecognitionRejected);
                _recognizer.RecognizeCompleted += new EventHandler<RecognizeCompletedEventArgs>(recognizer_RecognizeCompleted);

                _recognizer.LoadGrammar(new DictationGrammar());

                _recognizer.SetInputToDefaultAudioDevice();

                btnDurdur.Enabled = false;
                lblStatus.Text = "Hazır. Başlat'a tıklayın.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata! Konuşma motoru yüklenemedi. " +
                    "Sisteminizde bir konuşma tanıyıcı kurulu olmayabilir." +
                    "\n\nDetay: " + ex.Message, "Kritik Hata");
                btnBaslat.Enabled = false;
                btnDurdur.Enabled = false;
            }
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (_recognizer == null) return;

            _recognizer.RecognizeAsync(RecognizeMode.Multiple);

            lblStatus.Text = "Dinleniyor...";
            btnBaslat.Enabled = false;
            btnDurdur.Enabled = true;
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (_recognizer == null) return;

            _recognizer.RecognizeAsyncStop();

            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
        }
        void recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            richTextBox1.AppendText(e.Result.Text + " ");
            lblStatus.Text = "Tanındı.";
        }
        void recognizer_SpeechHypothesized(object sender, SpeechHypothesizedEventArgs e)
        {
            lblStatus.Text = "Algılanıyor...";
        }
        void recognizer_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            lblStatus.Text = "Anlaşılamadı.";
        }
        void recognizer_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            if (btnBaslat.Enabled == false) 
            {
                btnBaslat.Enabled = true;
                btnDurdur.Enabled = false;
            }
            lblStatus.Text = "Durdu.";
        }

    }
}