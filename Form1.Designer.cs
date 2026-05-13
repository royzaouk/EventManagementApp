namespace assign1_RoyZaouk
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gb_event = new System.Windows.Forms.GroupBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.lbl_date = new System.Windows.Forms.Label();
            this.lbl_country = new System.Windows.Forms.Label();
            this.lbl_seats = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.dtp_date = new System.Windows.Forms.DateTimePicker();
            this.numupdown_seats = new System.Windows.Forms.NumericUpDown();
            this.cb_country = new System.Windows.Forms.ComboBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.btn_eventsupten = new System.Windows.Forms.Button();
            this.btn_numseats = new System.Windows.Forms.Button();
            this.btn_noseats = new System.Windows.Forms.Button();
            this.btn_distinctcountry = new System.Windows.Forms.Button();
            this.gb_search = new System.Windows.Forms.GroupBox();
            this.txt_searchname = new System.Windows.Forms.TextBox();
            this.dtp_searchdate = new System.Windows.Forms.DateTimePicker();
            this.listEvents = new System.Windows.Forms.ListBox();
            this.txt_readsearch = new System.Windows.Forms.TextBox();
            this.gb_event.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numupdown_seats)).BeginInit();
            this.gb_search.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_event
            // 
            this.gb_event.Controls.Add(this.btn_remove);
            this.gb_event.Controls.Add(this.btn_add);
            this.gb_event.Controls.Add(this.cb_country);
            this.gb_event.Controls.Add(this.numupdown_seats);
            this.gb_event.Controls.Add(this.dtp_date);
            this.gb_event.Controls.Add(this.txt_name);
            this.gb_event.Controls.Add(this.lbl_seats);
            this.gb_event.Controls.Add(this.lbl_country);
            this.gb_event.Controls.Add(this.lbl_date);
            this.gb_event.Controls.Add(this.lbl_name);
            this.gb_event.Location = new System.Drawing.Point(32, 25);
            this.gb_event.Name = "gb_event";
            this.gb_event.Size = new System.Drawing.Size(364, 289);
            this.gb_event.TabIndex = 0;
            this.gb_event.TabStop = false;
            this.gb_event.Text = "Event";
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.Location = new System.Drawing.Point(20, 36);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(44, 16);
            this.lbl_name.TabIndex = 0;
            this.lbl_name.Text = "Name";
            // 
            // lbl_date
            // 
            this.lbl_date.AutoSize = true;
            this.lbl_date.Location = new System.Drawing.Point(20, 72);
            this.lbl_date.Name = "lbl_date";
            this.lbl_date.Size = new System.Drawing.Size(36, 16);
            this.lbl_date.TabIndex = 1;
            this.lbl_date.Text = "Date";
            // 
            // lbl_country
            // 
            this.lbl_country.AutoSize = true;
            this.lbl_country.Location = new System.Drawing.Point(20, 113);
            this.lbl_country.Name = "lbl_country";
            this.lbl_country.Size = new System.Drawing.Size(52, 16);
            this.lbl_country.TabIndex = 2;
            this.lbl_country.Text = "Country";
            // 
            // lbl_seats
            // 
            this.lbl_seats.AutoSize = true;
            this.lbl_seats.Location = new System.Drawing.Point(20, 155);
            this.lbl_seats.Name = "lbl_seats";
            this.lbl_seats.Size = new System.Drawing.Size(42, 16);
            this.lbl_seats.TabIndex = 3;
            this.lbl_seats.Text = "Seats";
            // 
            // txt_name
            // 
            this.txt_name.Location = new System.Drawing.Point(90, 36);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(200, 22);
            this.txt_name.TabIndex = 4;
            // 
            // dtp_date
            // 
            this.dtp_date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_date.Location = new System.Drawing.Point(90, 72);
            this.dtp_date.Name = "dtp_date";
            this.dtp_date.Size = new System.Drawing.Size(200, 22);
            this.dtp_date.TabIndex = 5;
            this.dtp_date.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // numupdown_seats
            // 
            this.numupdown_seats.Location = new System.Drawing.Point(90, 155);
            this.numupdown_seats.Name = "numupdown_seats";
            this.numupdown_seats.Size = new System.Drawing.Size(200, 22);
            this.numupdown_seats.TabIndex = 6;
            // 
            // cb_country
            // 
            this.cb_country.FormattingEnabled = true;
            this.cb_country.Location = new System.Drawing.Point(89, 110);
            this.cb_country.Name = "cb_country";
            this.cb_country.Size = new System.Drawing.Size(201, 24);
            this.cb_country.TabIndex = 7;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(89, 194);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(201, 35);
            this.btn_add.TabIndex = 8;
            this.btn_add.Text = "Add Event";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_remove
            // 
            this.btn_remove.Location = new System.Drawing.Point(89, 235);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(201, 35);
            this.btn_remove.TabIndex = 9;
            this.btn_remove.Text = "Remove Event";
            this.btn_remove.UseVisualStyleBackColor = true;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // btn_eventsupten
            // 
            this.btn_eventsupten.Location = new System.Drawing.Point(417, 30);
            this.btn_eventsupten.Name = "btn_eventsupten";
            this.btn_eventsupten.Size = new System.Drawing.Size(299, 53);
            this.btn_eventsupten.TabIndex = 1;
            this.btn_eventsupten.Text = "Get Events With Seats > 10";
            this.btn_eventsupten.UseVisualStyleBackColor = true;
            this.btn_eventsupten.Click += new System.EventHandler(this.btn_eventsupten_Click);
            // 
            // btn_numseats
            // 
            this.btn_numseats.Location = new System.Drawing.Point(736, 30);
            this.btn_numseats.Name = "btn_numseats";
            this.btn_numseats.Size = new System.Drawing.Size(299, 53);
            this.btn_numseats.TabIndex = 1;
            this.btn_numseats.Text = "Get Number Of Seats In All Events";
            this.btn_numseats.UseVisualStyleBackColor = true;
            this.btn_numseats.Click += new System.EventHandler(this.btn_numseats_Click);
            // 
            // btn_noseats
            // 
            this.btn_noseats.Location = new System.Drawing.Point(736, 106);
            this.btn_noseats.Name = "btn_noseats";
            this.btn_noseats.Size = new System.Drawing.Size(299, 53);
            this.btn_noseats.TabIndex = 1;
            this.btn_noseats.Text = "Get Events With No Seats";
            this.btn_noseats.UseVisualStyleBackColor = true;
            this.btn_noseats.Click += new System.EventHandler(this.btn_noseats_Click);
            // 
            // btn_distinctcountry
            // 
            this.btn_distinctcountry.Location = new System.Drawing.Point(417, 106);
            this.btn_distinctcountry.Name = "btn_distinctcountry";
            this.btn_distinctcountry.Size = new System.Drawing.Size(299, 53);
            this.btn_distinctcountry.TabIndex = 1;
            this.btn_distinctcountry.Text = "Get All DIstinct Country";
            this.btn_distinctcountry.UseVisualStyleBackColor = true;
            this.btn_distinctcountry.Click += new System.EventHandler(this.btn_distinctcountry_Click);
            // 
            // gb_search
            // 
            this.gb_search.Controls.Add(this.dtp_searchdate);
            this.gb_search.Controls.Add(this.txt_searchname);
            this.gb_search.Location = new System.Drawing.Point(417, 195);
            this.gb_search.Name = "gb_search";
            this.gb_search.Size = new System.Drawing.Size(618, 119);
            this.gb_search.TabIndex = 2;
            this.gb_search.TabStop = false;
            this.gb_search.Text = "Search";
            // 
            // txt_searchname
            // 
            this.txt_searchname.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txt_searchname.Location = new System.Drawing.Point(25, 52);
            this.txt_searchname.Name = "txt_searchname";
            this.txt_searchname.Size = new System.Drawing.Size(213, 22);
            this.txt_searchname.TabIndex = 0;
            this.txt_searchname.Text = "Name";
            this.txt_searchname.TextChanged += new System.EventHandler(this.txt_searchname_TextChanged);
            // 
            // dtp_searchdate
            // 
            this.dtp_searchdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_searchdate.Location = new System.Drawing.Point(319, 51);
            this.dtp_searchdate.Name = "dtp_searchdate";
            this.dtp_searchdate.Size = new System.Drawing.Size(263, 22);
            this.dtp_searchdate.TabIndex = 1;
            this.dtp_searchdate.ValueChanged += new System.EventHandler(this.dtp_searchdate_ValueChanged);
            // 
            // listEvents
            // 
            this.listEvents.FormattingEnabled = true;
            this.listEvents.ItemHeight = 16;
            this.listEvents.Location = new System.Drawing.Point(32, 332);
            this.listEvents.Name = "listEvents";
            this.listEvents.Size = new System.Drawing.Size(364, 260);
            this.listEvents.TabIndex = 3;
            // 
            // txt_readsearch
            // 
            this.txt_readsearch.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.txt_readsearch.Location = new System.Drawing.Point(417, 332);
            this.txt_readsearch.Multiline = true;
            this.txt_readsearch.Name = "txt_readsearch";
            this.txt_readsearch.ReadOnly = true;
            this.txt_readsearch.Size = new System.Drawing.Size(618, 258);
            this.txt_readsearch.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1070, 653);
            this.Controls.Add(this.txt_readsearch);
            this.Controls.Add(this.listEvents);
            this.Controls.Add(this.gb_search);
            this.Controls.Add(this.btn_distinctcountry);
            this.Controls.Add(this.btn_noseats);
            this.Controls.Add(this.btn_numseats);
            this.Controls.Add(this.btn_eventsupten);
            this.Controls.Add(this.gb_event);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gb_event.ResumeLayout(false);
            this.gb_event.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numupdown_seats)).EndInit();
            this.gb_search.ResumeLayout(false);
            this.gb_search.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_event;
        private System.Windows.Forms.Label lbl_date;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.NumericUpDown numupdown_seats;
        private System.Windows.Forms.DateTimePicker dtp_date;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label lbl_seats;
        private System.Windows.Forms.Label lbl_country;
        private System.Windows.Forms.ComboBox cb_country;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_eventsupten;
        private System.Windows.Forms.Button btn_numseats;
        private System.Windows.Forms.Button btn_noseats;
        private System.Windows.Forms.Button btn_distinctcountry;
        private System.Windows.Forms.GroupBox gb_search;
        private System.Windows.Forms.DateTimePicker dtp_searchdate;
        private System.Windows.Forms.TextBox txt_searchname;
        private System.Windows.Forms.ListBox listEvents;
        private System.Windows.Forms.TextBox txt_readsearch;
    }
}

