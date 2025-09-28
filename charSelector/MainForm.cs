/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/25/2025
 * Time: 11:41 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace charSelector
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
			try{
				int x = int.Parse(this.textBox1.Text);
				this.textBox2.Text = ((char)x).ToString();
			}catch{};
		}
        //ȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄ
        //ȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄȄ
        void Button3Click(object sender, EventArgs e)
		{
			fontDialog1.ShowDialog();
			try{
				this.textBox2.Font = fontDialog1.Font;
			}catch{};
		}
	}
}
