using Physics_Simulation.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Physics_Simulation
{
    public partial class welcomeScreen : Form

    {
        private readonly System.Windows.Forms.Timer buttonTextAnimationTimer;
        private string nextRefractionText;
        private string nextQuestionsText;
        private int buttonTextAnimationStep;
        private Size bArrowBaseSize;

        public welcomeScreen()
        {
            InitializeComponent();
            buttonTextAnimationTimer = new System.Windows.Forms.Timer { Interval = 15 };
            buttonTextAnimationTimer.Tick += buttonTextAnimation_Tick;

            this.DoubleBuffered = true;

            // Sets the opactiy to 0 for the fade in animation
            this.Opacity = 0;

            // Disables annoying windows sounds
            this.AcceptButton = null;
        }

        // Used for all winforms so made public
        public class systemWideVariables
        {
            public static string titleVersion = "V1.3.0";
            public static string whichSim = "";
            public static bool isRandom = true;
        }

        private int initY;
        private void getInitY()
        {
            initY = this.DesktopLocation.Y;
        }


        private void leavingAnimation()
        {
            bArrow.Enabled = false;

  

                getInitY();
                int x = this.DesktopLocation.X;
                int y = this.DesktopLocation.Y;
                int count = 5;
                while (y < (this.Height * 1))
                {
                    this.Opacity -= 0.05; // Gradually decrease opacity for fade effect
                    this.Location = new Point(x, y);
                    y = y + count;
                    Thread.Sleep(1);
                    count++;

                }
            

            this.Hide();

        }

        private async Task showingAnimation()
        {

            this.Opacity = 0; // Start with fully transparent

            this.Show();
            this.Refresh();
            // Forces the initial frame to paint before sliding

    
                int x = this.DesktopLocation.X;
                int y = this.DesktopLocation.Y;
                this.Location = new Point(x, initY);

                int count = 60 - initY / 20; // Calculate the step size based on the initial Y position


                fadeIn.Enabled = true;
                bArrow.Enabled = true;

            
        }



        private void button1_Click(object sender, EventArgs e) // Refraction
        {
            refractionInteract.BackColor = Color.White;

            // Sets the var to tell the program which forms need to be loaded
            systemWideVariables.whichSim = "refraction";



            leavingAnimation();

            // Creates an instance of the refraction form when
            // the button is pressed
            if (refractionInteract.Text == "Interactive Mode")
            {
                rInteract RInteract = new rInteract();
                RInteract.ShowDialog();
            }
            else if (refractionInteract.Text == "Quick Play")
            {
                systemWideVariables.isRandom = true;
                refractionQuestions RQuestions = new refractionQuestions();
                RQuestions.ShowDialog();
            }
            else
            {
                systemWideVariables.isRandom = false;
                refractionQuestions RQuestions = new refractionQuestions();
                RQuestions.ShowDialog();
            }


            showingAnimation();




        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void updateTheme()
        {


      
                energySaver.BackColor = Color.Red;
                energySaver.FlatStyle = FlatStyle.Standard;

            

        }

        private void welcomeScreen_Load(object sender, EventArgs e)
        {




            bArrow.Height -= 20;
            bArrow.Height -= 20;
            bArrow.Size = new Size(bArrow.Width + 4, bArrow.Height + 4);
            bArrowBaseSize = bArrow.Size;

            theme.FlatAppearance.BorderSize = 0;
            energySaver.FlatAppearance.BorderSize = 0;
            energySaver.FlatAppearance.MouseOverBackColor = Color.Blue;



            // Sets the form text as the version num defined by the class attribute
            // TitleVersion
            this.Text = systemWideVariables.titleVersion;

            // Sets the right theme
            updateTheme();

            // Triggers the fade in animation
            fadeIn.Enabled = true;

            // Chnages font to a nicer one for both buttons
            wTxt.Font = new Font("Microsoft Sans Serif", 21, FontStyle.Bold);
            refractionInteract.Font = new Font("Microsoft Sans Serif", 20);
            questions.Font = new Font("Microsoft Sans Serif", 20);

            refractionInteract.FlatAppearance.BorderSize = 2;
            questions.FlatAppearance.BorderSize = 2;


            // Keeps sizing consistant
            refractionInteract.Height = Convert.ToInt32(wTxt.Height / 1.5);
            refractionInteract.Width = Convert.ToInt32(wTxt.Width / 1.5);

            questions.Size = refractionInteract.Size;
            refractionInteract.Height = questions.Height;



            // Adds small amount of padding to the welcome text.

            wTxt.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);

 




        }

        // For fade in animation
        private void fadeIn_Tick(object sender, EventArgs e)
        {
            // Gradually increase the form's opacity
            if (this.Opacity < 1)
            {
                this.Opacity += 0.1;
            }

            // When fully solid stop the timer
            else
            {
                fadeIn.Enabled = false;
            }
        }

        private void waves_Click(object sender, EventArgs e)
        {

        }

        private void refraction_MouseEnter(object sender, EventArgs e)
        {
            refractionInteract.BackColor = Color.Blue;
            refractionInteract.ForeColor = Color.White;
        }

        private void refraction_MouseLeave(object sender, EventArgs e)
        {

            refractionInteract.BackColor = Color.Black;
            refractionInteract.ForeColor = Color.White;
            wTxt.ForeColor = Color.White;


        }

        private void waves_MouseEnter(object sender, EventArgs e)
        {

        }

        private void waves_MouseLeave(object sender, EventArgs e)
        {

        }

        private void refraction_MouseDown(object sender, MouseEventArgs e)
        {
            wTxt.ForeColor = Color.Blue;
        }

        private void waves_MouseDown(object sender, MouseEventArgs e)
        {
            wTxt.ForeColor = Color.OrangeRed;
        }

        private void welcomeScreen_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void wTxt_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void themePrompt_Tick(object sender, EventArgs e)
        {
            string defaultText = "Physics Simulations!";
            if (wTxt.Text == defaultText)
            {
                wTxt.Text = "Waves is currently unavailable";
            }
            else
            {
                wTxt.Text = defaultText;
            }
        }

        private void settings_Click(object sender, EventArgs e)
        {

            // Applies changes
            updateTheme();


        }

        private void settings_MouseEnter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void theme_MouseDown(object sender, MouseEventArgs e)
        {


        }

        private void theme_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void cMove_Tick(object sender, EventArgs e)
        {

        }

        private void energySaver_Click(object sender, EventArgs e)
        {


            


        }

        private void themeTip_Popup(object sender, PopupEventArgs e)
        {

        }

        private void AnimateButtonTextChanges(string refractionText, string questionText)
        {
            nextRefractionText = refractionText;
            nextQuestionsText = questionText;

            if (!buttonTextAnimationTimer.Enabled)
            {
                buttonTextAnimationStep = 0;
                buttonTextAnimationTimer.Start();
            }
        }

        private void buttonTextAnimation_Tick(object sender, EventArgs e)
        {
            buttonTextAnimationStep++;
            float fadeAmount = buttonTextAnimationStep <= 5
                ? buttonTextAnimationStep / 5f
                : (10 - buttonTextAnimationStep) / 5f;

            foreach (Button button in new[] { refractionInteract, questions })
            {
                Color background = button.BackColor;
                button.ForeColor = Color.FromArgb(
                    (int)(Color.White.R + (background.R - Color.White.R) * fadeAmount),
                    (int)(Color.White.G + (background.G - Color.White.G) * fadeAmount),
                    (int)(Color.White.B + (background.B - Color.White.B) * fadeAmount));
            }

            if (buttonTextAnimationStep == 5)
            {
                refractionInteract.Text = nextRefractionText;
                questions.Text = nextQuestionsText;
            }
            else if (buttonTextAnimationStep >= 10)
            {
                buttonTextAnimationTimer.Stop();
                buttonTextAnimationStep = 0;
                refractionInteract.ForeColor = Color.White;
                questions.ForeColor = Color.White;
            }
        }

        private void questions_Click(object sender, EventArgs e)
        {
            if (questions.Text == "   Questions   ")
            {
                AnimateButtonTextChanges("Quick Play", "Custom");
            }
            else if (questions.Text == "Custom")
            {
                AnimateButtonTextChanges("Play Custom", "Build questions");

            }
            else
            {
                refractionBuilder refractionBuilder = new refractionBuilder();
                refractionBuilder.ShowDialog();
            }

        }

        private void questions_MouseEnter(object sender, EventArgs e)
        {
            questions.BackColor = Color.Blue;
            questions.ForeColor = Color.White;
        }

        private void questions_MouseLeave(object sender, EventArgs e)
        {
            questions.BackColor = Color.Black;
            questions.ForeColor = Color.White;
        }

        private void bArrow_Click(object sender, EventArgs e)
        {

            if (refractionInteract.Text == "Quick Play")
            {
                AnimateButtonTextChanges("Interactive Mode", "   Questions   ");
            }
            else if (refractionInteract.Text == "Play Custom")
            {
                AnimateButtonTextChanges("Quick Play", "Custom");
            }
            else
            {
                fadeOut.Enabled = true;
            }




        }

        private void bArrow_MouseEnter(object sender, EventArgs e)
        {
            bArrowSizeDown.Stop();
            bArrowSizeUp.Start();
        }

        private void bArrowSize_Popup(object sender, PopupEventArgs e)
        {


        }



        private void bArrowSize_Tick(object sender, EventArgs e)
        {
            bArrowSizeDown.Stop();

            Size targetSize = new Size(
                bArrowBaseSize.Width + 10,
                bArrowBaseSize.Height + 10);
            bArrow.Size = new Size(
                Math.Min(bArrow.Width + 2, targetSize.Width),
                Math.Min(bArrow.Height + 2, targetSize.Height));

            if (bArrow.Size == targetSize)
            {
                bArrowSizeUp.Stop();
            }
        }

        private void bArrow_MouseLeave(object sender, EventArgs e)
        {
            bArrowSizeUp.Stop();
            bArrowSizeDown.Start();
        }

        private void bArrowSIzeDown_Tick(object sender, EventArgs e)
        {
            bArrowSizeUp.Stop();
            bArrow.BorderStyle = BorderStyle.None;
            bArrow.Size = new Size(
                Math.Max(bArrow.Width - 2, bArrowBaseSize.Width),
                Math.Max(bArrow.Height - 2, bArrowBaseSize.Height));

            if (bArrow.Size == bArrowBaseSize)
            {
                bArrowSizeDown.Stop();
            }
        }


        int questionsHeight = 4;
        private void QuestionsExpand_Tick(object sender, EventArgs e)
        {

        }

        private void QuestionsCollapse_Tick(object sender, EventArgs e)
        {

        }

        private void bArrow_MouseDown(object sender, MouseEventArgs e)
        {
            // bArrow.BorderStyle = BorderStyle.FixedSingle;
        }

        private void bArrow_MouseUp(object sender, MouseEventArgs e)
        {
            // bArrow.BorderStyle = BorderStyle.None;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (wTxt.Text == "Refraction Simulation\r\n")
            {
                wTxt.Text = "Improved design (again)!!\r\n";
            }
            else
            {
                wTxt.Text = "Refraction Simulation\r\n";
            }
        }

        private void bArrow_Paint(object sender, PaintEventArgs e)
        {
        }

        private void questions_MouseDown(object sender, MouseEventArgs e)
        {
            wTxt.ForeColor = Color.Blue;
        }

        private void questions_MouseUp(object sender, MouseEventArgs e)
        {
            wTxt.ForeColor = Color.White;
        }

        private void fadeOut_Tick(object sender, EventArgs e)
        {
            // Gradually increase the form's opacity
            if (this.Opacity > 0)
            {
                this.Opacity -= 0.1;
            }

            // When fully solid stop the timer
            else
            {
                this.Close();
                fadeIn.Enabled = false;
            }
        }
    }
}
