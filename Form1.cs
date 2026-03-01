using System.Net;
using System.Windows.Forms;

namespace papeldibujo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDibujar_Click(object sender, EventArgs e)
        {
            Graphics papel;
            papel = pictureBox1.CreateGraphics();
            Bitmap ima = new Bitmap(@"C:\Users\Jhovany\Pictures\09d9941b495596fee13ec7ea4358d5a0_browser.jpeg");
            Pen lápiz = new Pen(Color.Black);
            SolidBrush pincelRelleno = new SolidBrush(Color.Gray);
            papel.DrawRectangle(lápiz, 10, 10, 100, 50);
            papel.DrawLine(lápiz, 10, 10, 110, 60);
            papel.DrawRectangle(lápiz, 10, 80, 100, 50);
            papel.DrawEllipse(lápiz, 10, 80, 100, 50);
            papel.FillEllipse(pincelRelleno, 10, 150, 100, 50);
            papel.DrawRectangle(lápiz, 130, 10, 150, 150);
            papel.DrawImage(ima, 130, 10, 300, 300);
            papel.DrawLine(lápiz, 20, 80, 70, 10);
            papel.DrawLine(lápiz, 70, 10, 120, 80);
            papel.DrawLine(lápiz, 20, 80, 120, 80);
            papel.DrawRectangle(lápiz, 5, 5, 50, /* 70 */50);



            int área;
            int longitud=20;
            int ancho=10;
            /*longitud = 20;
            ancho = 10;*/
            área = longitud * ancho;
            MessageBox.Show("El área es: " + Convert.ToString(área));
            int mitad = 20000 * (1 / 2);
            MessageBox.Show("es"+mitad);


            int centavos = 101;
            int dólares, centavosRestantes;
            dólares = centavos / 100;
            centavosRestantes = centavos % 100;
            MessageBox.Show("son " +dólares +"Dólares"+ " con " +centavosRestantes+" centavos");
            // se convierte en 2
            // se convierte en 34

            // Agregue instrucciones de asignación para dividir
            //totalSegundos en dos variables: minutos y segundos.
            int totalSegundos = 310;
            int minutos, segundos;
            minutos = totalSegundos / 60;
            segundos = totalSegundos % 60;
            MessageBox.Show("minutos: "+ minutos+ " con "+ segundos+" segundos");

            //
            MessageBox.Show("5"+"5"+5+5);
            MessageBox.Show("5" + "5" + (5 + 5));

        }
    }
}
