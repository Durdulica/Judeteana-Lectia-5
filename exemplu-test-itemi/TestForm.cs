using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ExempluTestItemi
{
    public partial class TestForm : Form
    {
        private const int NrItemi = 9;
        private const int NrTipuri = 4;

        private List<Item> toti = new List<Item>();
        private List<Item> test = new List<Item>();
        private readonly Random rnd = new Random();

        private int indexCurent;
        private int punctaj = 1;

        public TestForm()
        {
            InitializeComponent();
        }

        private void TestForm_Load(object sender, EventArgs e)
        {
            string cale = Path.Combine(Application.StartupPath, "itemi.txt");
            if (!File.Exists(cale))
            {
                MessageBox.Show("Lipseste fisierul itemi.txt de langa aplicatie.", "Test geografie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sarite;
            toti = Date.CitesteItemi(cale, out sarite);
            if (sarite > 0)
            {
                MessageBox.Show("Randuri stricate, sarite: " + sarite, "Test geografie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private List<Item> AlegeItemii()
        {
            List<Item> ramase = toti.ToList();
            List<Item> ales = new List<Item>();

            for (int tip = 1; tip <= NrTipuri; tip++)
            {
                List<Item> deTip = ramase.Where(i => i.Tip == tip).ToList();
                Item item = deTip[rnd.Next(deTip.Count)];
                ales.Add(item);
                ramase.Remove(item);
            }

            while (ales.Count < NrItemi)
            {
                int poz = rnd.Next(ramase.Count);
                ales.Add(ramase[poz]);
                ramase.RemoveAt(poz);
            }

            return ales;
        }

        private void Amesteca(List<Item> lista)
        {
            for (int i = lista.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                Item aux = lista[i];
                lista[i] = lista[j];
                lista[j] = aux;
            }
        }

        private bool PoateFiPornit()
        {
            if (toti.Count < NrItemi)
            {
                MessageBox.Show("Sunt prea putini itemi in fisier (minim " + NrItemi + ").", "Test geografie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            for (int tip = 1; tip <= NrTipuri; tip++)
            {
                if (!toti.Any(i => i.Tip == tip))
                {
                    MessageBox.Show("Lipsesc itemii de tip " + tip + ".", "Test geografie",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!PoateFiPornit())
            {
                return;
            }

            test = AlegeItemii();
            Amesteca(test);
            indexCurent = 0;
            punctaj = 1;
            lblPunctaj.Text = "Punctaj: " + punctaj;
            AfiseazaItem();
        }

        private void AfiseazaItem()
        {
            Item item = test[indexCurent];
            lblTip.Text = "Item " + (indexCurent + 1) + " din " + test.Count + " - tip " + item.Tip;
            lblEnunt.Text = item.Enunt;
            lblRezultat.Text = "";

            pnlTip1.Visible = item.Tip == 1;
            pnlTip2.Visible = item.Tip == 2;
            pnlTip3.Visible = item.Tip == 3;
            pnlTip4.Visible = item.Tip == 4;

            txtRaspuns.Clear();
            rbV1.Checked = rbV2.Checked = rbV3.Checked = rbV4.Checked = false;
            chkV1.Checked = chkV2.Checked = chkV3.Checked = chkV4.Checked = false;
            rbAdevarat.Checked = rbFals.Checked = false;

            rbV1.Text = item.Variante[0];
            rbV2.Text = item.Variante[1];
            rbV3.Text = item.Variante[2];
            rbV4.Text = item.Variante[3];
            chkV1.Text = item.Variante[0];
            chkV2.Text = item.Variante[1];
            chkV3.Text = item.Variante[2];
            chkV4.Text = item.Variante[3];

            btnRaspunde.Visible = true;
            btnRaspunde.Enabled = true;
            btnUrmatorul.Enabled = false;
        }

        private string RaspunsulDat(Item item)
        {
            string dat = "";
            switch (item.Tip)
            {
                case 1:
                    dat = txtRaspuns.Text;
                    break;
                case 2:
                    if (rbV1.Checked) dat = "1";
                    else if (rbV2.Checked) dat = "2";
                    else if (rbV3.Checked) dat = "3";
                    else if (rbV4.Checked) dat = "4";
                    break;
                case 3:
                    if (chkV1.Checked) dat += "1";
                    if (chkV2.Checked) dat += "2";
                    if (chkV3.Checked) dat += "3";
                    if (chkV4.Checked) dat += "4";
                    break;
                case 4:
                    if (rbAdevarat.Checked) dat = "1";
                    else if (rbFals.Checked) dat = "0";
                    break;
            }
            return dat;
        }

        private bool EsteCorect(Item item)
        {
            return RaspunsulDat(item).Trim() == item.Raspuns.Trim();
        }

        private void btnRaspunde_Click(object sender, EventArgs e)
        {
            if (EsteCorect(test[indexCurent]))
            {
                punctaj++;
                lblRezultat.Text = "Corect";
            }
            else
            {
                lblRezultat.Text = "Gresit";
            }

            lblPunctaj.Text = "Punctaj: " + punctaj;
            btnRaspunde.Enabled = false;
            btnUrmatorul.Enabled = true;
        }

        private void btnUrmatorul_Click(object sender, EventArgs e)
        {
            indexCurent++;
            if (indexCurent < test.Count)
            {
                AfiseazaItem();
                return;
            }
            TerminaTestul();
        }

        private void TerminaTestul()
        {
            pnlTip1.Visible = pnlTip2.Visible = pnlTip3.Visible = pnlTip4.Visible = false;
            btnRaspunde.Visible = false;
            btnUrmatorul.Enabled = false;
            lblTip.Text = "";
            lblEnunt.Text = "Test terminat. Apasa Start test pentru unul nou.";
            lblRezultat.Text = "";
            MessageBox.Show("Punctaj final: " + punctaj + " din " + (NrItemi + 1), "Test geografie",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
