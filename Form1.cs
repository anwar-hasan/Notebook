using My_Notoebook.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace My_Notoebook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ChangeInputLanguage(string langCode)
        {
            if (langCode != "ar" && langCode != "en")
            {
                MessageBox.Show("اللغة غير مدعومة. فقط العربية أو الإنجليزية.");
                return;
            }

            InputLanguage targetLang = null;

            // البحث عن اللغة المطلوبة ضمن اللغات المثبتة
            foreach (InputLanguage lang in InputLanguage.InstalledInputLanguages)
            {
                if (lang.Culture.TwoLetterISOLanguageName.Equals(langCode, StringComparison.OrdinalIgnoreCase))
                {
                    targetLang = lang;
                    break;
                }
            }

            // تغيير لغة الإدخال إذا تم العثور عليها
            if (targetLang != null)
            {
                InputLanguage.CurrentInputLanguage = targetLang;
            }
            else
            {
                MessageBox.Show($"اللغة '{langCode}' غير مثبتة على النظام.");
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ChangeInputLanguage("ar");



        }
        private async Task SendTelegramMessage(string botToken, string chatId, string message)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = $"https://api.telegram.org/bot{botToken}/sendMessage?chat_id={chatId}&text={Uri.EscapeDataString(message)}";
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                        MessageBox.Show("تم إرسال الرسالة بنجاح!");
                    else
                        MessageBox.Show("فشل الإرسال. تحقق من التوكن أو رقم الدردشة.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ: " + ex.Message);
                }
            }
        }
        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                rhTxttBx.Font = fontDialog1.Font;
            }
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                rhTxttBx.ForeColor = colorDialog1.Color;
            }
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rhTxttBx.RightToLeft= RightToLeft.No;
            ChangeInputLanguage("en");
        }

        private void arabicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rhTxttBx.RightToLeft = RightToLeft.Yes;
            ChangeInputLanguage("ar");
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text File (*.txt)|*.txt";
            saveFileDialog.Title = "حفظ الملف";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(saveFileDialog.FileName).ToLower() == ".rtf")
                {
                    // حفظ مع التنسيق
                    rhTxttBx.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                  //  حفظ كنص عادي بدون تنسيق
                        rhTxttBx.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void sentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string phone = "";
            string message = rhTxttBx.Text;

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(message))
            {
                MessageBox.Show("الرجاء إدخال الرقم والرسالة");
                return;
            }

            string encodedMessage = Uri.EscapeDataString(message);

            string url = $"https://wa.me/{phone}?text={encodedMessage}";

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void telegramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string botToken = "";
            string ChatID = "";
            string message = rhTxttBx.Text;
            SendTelegramMessage(botToken, ChatID, message);
        }
    }
}