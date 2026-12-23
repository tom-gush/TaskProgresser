namespace TaskProgresser.WinForms.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_OpenMainWindow;
            System.Windows.Forms.ToolStripSeparator ToolStripSeparator;
            System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_CloseApp;
            System.Windows.Forms.Label Label_CurDateTimeTitle;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            System.Windows.Forms.Panel PNL_ActiveTasks;
            System.Windows.Forms.Panel PNL_CompletedTasks;
            TaskProgresser.WinForms.Components.Controls.TaskControl TSC_TestActive;
            TaskProgresser.Core.Models.TaskItem taskItem3 = new TaskProgresser.Core.Models.TaskItem();
            TaskProgresser.WinForms.Components.Controls.TaskControl TSC_TestDone;
            TaskProgresser.Core.Models.TaskItem taskItem4 = new TaskProgresser.Core.Models.TaskItem();
            this.MainIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.MainContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TopPanel = new System.Windows.Forms.Panel();
            this.BTN_Logout = new System.Windows.Forms.Button();
            this.LBL_Username = new System.Windows.Forms.Label();
            this.LBL_UsernameTitle = new System.Windows.Forms.Label();
            this.Label_CurrentDateTime = new System.Windows.Forms.Label();
            this.BTN_Add = new System.Windows.Forms.Button();
            this.BottomPanel = new System.Windows.Forms.Panel();
            this.BTN_Statistics = new System.Windows.Forms.Button();
            this.BTN_Update = new System.Windows.Forms.Button();
            this.TabControl = new System.Windows.Forms.TabControl();
            this.TabPage_Active = new System.Windows.Forms.TabPage();
            this.TabPage_Completed = new System.Windows.Forms.TabPage();
            this.TBL_ActiveTasks = new System.Windows.Forms.TableLayoutPanel();
            this.TBL_CompletedTasks = new System.Windows.Forms.TableLayoutPanel();
            ToolStripMenuItem_OpenMainWindow = new System.Windows.Forms.ToolStripMenuItem();
            ToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            ToolStripMenuItem_CloseApp = new System.Windows.Forms.ToolStripMenuItem();
            Label_CurDateTimeTitle = new System.Windows.Forms.Label();
            PNL_ActiveTasks = new System.Windows.Forms.Panel();
            PNL_CompletedTasks = new System.Windows.Forms.Panel();
            TSC_TestActive = new TaskProgresser.WinForms.Components.Controls.TaskControl();
            TSC_TestDone = new TaskProgresser.WinForms.Components.Controls.TaskControl();
            this.MainContextMenu.SuspendLayout();
            this.TopPanel.SuspendLayout();
            this.BottomPanel.SuspendLayout();
            this.TabControl.SuspendLayout();
            this.TabPage_Active.SuspendLayout();
            this.TabPage_Completed.SuspendLayout();
            PNL_ActiveTasks.SuspendLayout();
            this.TBL_ActiveTasks.SuspendLayout();
            PNL_CompletedTasks.SuspendLayout();
            this.TBL_CompletedTasks.SuspendLayout();
            this.SuspendLayout();
            // 
            // ToolStripMenuItem_OpenMainWindow
            // 
            ToolStripMenuItem_OpenMainWindow.Name = "ToolStripMenuItem_OpenMainWindow";
            ToolStripMenuItem_OpenMainWindow.Size = new System.Drawing.Size(206, 24);
            ToolStripMenuItem_OpenMainWindow.Text = "Головне вікно";
            ToolStripMenuItem_OpenMainWindow.Click += new System.EventHandler(this.ToolStripMenuItem_OpenMainWindow_Click);
            // 
            // ToolStripSeparator
            // 
            ToolStripSeparator.Name = "ToolStripSeparator";
            ToolStripSeparator.Size = new System.Drawing.Size(203, 6);
            // 
            // ToolStripMenuItem_CloseApp
            // 
            ToolStripMenuItem_CloseApp.Name = "ToolStripMenuItem_CloseApp";
            ToolStripMenuItem_CloseApp.Size = new System.Drawing.Size(206, 24);
            ToolStripMenuItem_CloseApp.Text = "Закрити програму";
            ToolStripMenuItem_CloseApp.Click += new System.EventHandler(this.ToolStripMenuItem_CloseApp_Click);
            // 
            // Label_CurDateTimeTitle
            // 
            Label_CurDateTimeTitle.AutoSize = true;
            Label_CurDateTimeTitle.Location = new System.Drawing.Point(9, 21);
            Label_CurDateTimeTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label_CurDateTimeTitle.Name = "Label_CurDateTimeTitle";
            Label_CurDateTimeTitle.Size = new System.Drawing.Size(145, 16);
            Label_CurDateTimeTitle.TabIndex = 8;
            Label_CurDateTimeTitle.Text = "Поточна дата та час:";
            // 
            // MainIcon
            // 
            this.MainIcon.ContextMenuStrip = this.MainContextMenu;
            this.MainIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("MainIcon.Icon")));
            this.MainIcon.Text = "TaskProgresser.WinForms";
            this.MainIcon.Visible = true;
            this.MainIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.MainIcon_MouseDoubleClick);
            // 
            // MainContextMenu
            // 
            this.MainContextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MainContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            ToolStripMenuItem_OpenMainWindow,
            ToolStripSeparator,
            ToolStripMenuItem_CloseApp});
            this.MainContextMenu.Name = "MainContextMenu";
            this.MainContextMenu.Size = new System.Drawing.Size(207, 58);
            // 
            // TopPanel
            // 
            this.TopPanel.BackColor = System.Drawing.SystemColors.Control;
            this.TopPanel.Controls.Add(this.BTN_Logout);
            this.TopPanel.Controls.Add(this.LBL_Username);
            this.TopPanel.Controls.Add(this.LBL_UsernameTitle);
            this.TopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopPanel.Location = new System.Drawing.Point(0, 0);
            this.TopPanel.Margin = new System.Windows.Forms.Padding(4);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(849, 41);
            this.TopPanel.TabIndex = 1;
            // 
            // BTN_Logout
            // 
            this.BTN_Logout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_Logout.Location = new System.Drawing.Point(703, 6);
            this.BTN_Logout.Margin = new System.Windows.Forms.Padding(4);
            this.BTN_Logout.Name = "BTN_Logout";
            this.BTN_Logout.Size = new System.Drawing.Size(140, 28);
            this.BTN_Logout.TabIndex = 1;
            this.BTN_Logout.Text = "Вихід з аккаунта";
            this.BTN_Logout.UseVisualStyleBackColor = true;
            this.BTN_Logout.Click += new System.EventHandler(this.BTN_Logout_Click);
            // 
            // LBL_Username
            // 
            this.LBL_Username.AutoSize = true;
            this.LBL_Username.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LBL_Username.Location = new System.Drawing.Point(128, 11);
            this.LBL_Username.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LBL_Username.Name = "LBL_Username";
            this.LBL_Username.Size = new System.Drawing.Size(43, 20);
            this.LBL_Username.TabIndex = 1;
            this.LBL_Username.Text = "ім\'я";
            // 
            // LBL_UsernameTitle
            // 
            this.LBL_UsernameTitle.AutoSize = true;
            this.LBL_UsernameTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LBL_UsernameTitle.Location = new System.Drawing.Point(4, 11);
            this.LBL_UsernameTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LBL_UsernameTitle.Name = "LBL_UsernameTitle";
            this.LBL_UsernameTitle.Size = new System.Drawing.Size(117, 20);
            this.LBL_UsernameTitle.TabIndex = 0;
            this.LBL_UsernameTitle.Text = "Користувач";
            // 
            // Label_CurrentDateTime
            // 
            this.Label_CurrentDateTime.AutoSize = true;
            this.Label_CurrentDateTime.Location = new System.Drawing.Point(153, 21);
            this.Label_CurrentDateTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label_CurrentDateTime.Name = "Label_CurrentDateTime";
            this.Label_CurrentDateTime.Size = new System.Drawing.Size(126, 16);
            this.Label_CurrentDateTime.TabIndex = 9;
            this.Label_CurrentDateTime.Text = "11.05.2005 08:00 AM";
            // 
            // BTN_Add
            // 
            this.BTN_Add.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_Add.AutoSize = true;
            this.BTN_Add.Cursor = System.Windows.Forms.Cursors.Default;
            this.BTN_Add.Location = new System.Drawing.Point(685, 15);
            this.BTN_Add.Margin = new System.Windows.Forms.Padding(4);
            this.BTN_Add.Name = "BTN_Add";
            this.BTN_Add.Size = new System.Drawing.Size(155, 32);
            this.BTN_Add.TabIndex = 3;
            this.BTN_Add.Text = "Додати задачу";
            this.BTN_Add.UseVisualStyleBackColor = true;
            this.BTN_Add.Click += new System.EventHandler(this.BTN_Add_Click);
            // 
            // BottomPanel
            // 
            this.BottomPanel.BackColor = System.Drawing.SystemColors.Control;
            this.BottomPanel.Controls.Add(this.BTN_Statistics);
            this.BottomPanel.Controls.Add(this.BTN_Update);
            this.BottomPanel.Controls.Add(this.BTN_Add);
            this.BottomPanel.Controls.Add(this.Label_CurrentDateTime);
            this.BottomPanel.Controls.Add(Label_CurDateTimeTitle);
            this.BottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.BottomPanel.Location = new System.Drawing.Point(0, 488);
            this.BottomPanel.Margin = new System.Windows.Forms.Padding(4);
            this.BottomPanel.Name = "BottomPanel";
            this.BottomPanel.Size = new System.Drawing.Size(849, 55);
            this.BottomPanel.TabIndex = 2;
            // 
            // BTN_Statistics
            // 
            this.BTN_Statistics.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_Statistics.AutoSize = true;
            this.BTN_Statistics.Cursor = System.Windows.Forms.Cursors.Default;
            this.BTN_Statistics.Location = new System.Drawing.Point(452, 15);
            this.BTN_Statistics.Margin = new System.Windows.Forms.Padding(4);
            this.BTN_Statistics.Name = "BTN_Statistics";
            this.BTN_Statistics.Size = new System.Drawing.Size(124, 32);
            this.BTN_Statistics.TabIndex = 1;
            this.BTN_Statistics.Text = "Статистика";
            this.BTN_Statistics.UseVisualStyleBackColor = true;
            this.BTN_Statistics.Click += new System.EventHandler(this.BTN_Statistics_Click);
            // 
            // BTN_Update
            // 
            this.BTN_Update.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_Update.AutoSize = true;
            this.BTN_Update.Cursor = System.Windows.Forms.Cursors.Default;
            this.BTN_Update.Location = new System.Drawing.Point(579, 15);
            this.BTN_Update.Margin = new System.Windows.Forms.Padding(4);
            this.BTN_Update.Name = "BTN_Update";
            this.BTN_Update.Size = new System.Drawing.Size(99, 32);
            this.BTN_Update.TabIndex = 2;
            this.BTN_Update.Text = "Оновити";
            this.BTN_Update.UseVisualStyleBackColor = true;
            this.BTN_Update.Click += new System.EventHandler(this.BTN_Update_Click);
            // 
            // TabControl
            // 
            this.TabControl.Controls.Add(this.TabPage_Active);
            this.TabControl.Controls.Add(this.TabPage_Completed);
            this.TabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl.ImeMode = System.Windows.Forms.ImeMode.Katakana;
            this.TabControl.Location = new System.Drawing.Point(0, 41);
            this.TabControl.Margin = new System.Windows.Forms.Padding(4);
            this.TabControl.Name = "TabControl";
            this.TabControl.SelectedIndex = 0;
            this.TabControl.Size = new System.Drawing.Size(849, 447);
            this.TabControl.TabIndex = 3;
            // 
            // TabPage_Active
            // 
            this.TabPage_Active.Controls.Add(PNL_ActiveTasks);
            this.TabPage_Active.Location = new System.Drawing.Point(4, 25);
            this.TabPage_Active.Margin = new System.Windows.Forms.Padding(4);
            this.TabPage_Active.Name = "TabPage_Active";
            this.TabPage_Active.Size = new System.Drawing.Size(841, 418);
            this.TabPage_Active.TabIndex = 0;
            this.TabPage_Active.Text = "Активні задачі";
            this.TabPage_Active.UseVisualStyleBackColor = true;
            // 
            // TabPage_Completed
            // 
            this.TabPage_Completed.Controls.Add(PNL_CompletedTasks);
            this.TabPage_Completed.Location = new System.Drawing.Point(4, 25);
            this.TabPage_Completed.Margin = new System.Windows.Forms.Padding(4);
            this.TabPage_Completed.Name = "TabPage_Completed";
            this.TabPage_Completed.Size = new System.Drawing.Size(841, 418);
            this.TabPage_Completed.TabIndex = 2;
            this.TabPage_Completed.Text = "Завершені задачі";
            this.TabPage_Completed.UseVisualStyleBackColor = true;
            // 
            // PNL_ActiveTasks
            // 
            PNL_ActiveTasks.AutoScroll = true;
            PNL_ActiveTasks.BackColor = System.Drawing.SystemColors.ControlLight;
            PNL_ActiveTasks.Controls.Add(this.TBL_ActiveTasks);
            PNL_ActiveTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            PNL_ActiveTasks.Location = new System.Drawing.Point(0, 0);
            PNL_ActiveTasks.Margin = new System.Windows.Forms.Padding(0);
            PNL_ActiveTasks.Name = "PNL_ActiveTasks";
            PNL_ActiveTasks.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            PNL_ActiveTasks.Size = new System.Drawing.Size(841, 418);
            PNL_ActiveTasks.TabIndex = 1;
            // 
            // TBL_ActiveTasks
            // 
            this.TBL_ActiveTasks.AutoSize = true;
            this.TBL_ActiveTasks.ColumnCount = 1;
            this.TBL_ActiveTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.TBL_ActiveTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TBL_ActiveTasks.Controls.Add(TSC_TestActive, 0, 1);
            this.TBL_ActiveTasks.Dock = System.Windows.Forms.DockStyle.Top;
            this.TBL_ActiveTasks.Location = new System.Drawing.Point(3, 4);
            this.TBL_ActiveTasks.Name = "TBL_ActiveTasks";
            this.TBL_ActiveTasks.RowCount = 2;
            this.TBL_ActiveTasks.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.TBL_ActiveTasks.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.TBL_ActiveTasks.Size = new System.Drawing.Size(835, 203);
            this.TBL_ActiveTasks.TabIndex = 0;
            // 
            // PNL_CompletedTasks
            // 
            PNL_CompletedTasks.AutoScroll = true;
            PNL_CompletedTasks.BackColor = System.Drawing.SystemColors.ControlLight;
            PNL_CompletedTasks.Controls.Add(this.TBL_CompletedTasks);
            PNL_CompletedTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            PNL_CompletedTasks.Location = new System.Drawing.Point(0, 0);
            PNL_CompletedTasks.Margin = new System.Windows.Forms.Padding(0);
            PNL_CompletedTasks.Name = "PNL_CompletedTasks";
            PNL_CompletedTasks.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            PNL_CompletedTasks.Size = new System.Drawing.Size(841, 418);
            PNL_CompletedTasks.TabIndex = 1;
            // 
            // TBL_CompletedTasks
            // 
            this.TBL_CompletedTasks.AutoSize = true;
            this.TBL_CompletedTasks.ColumnCount = 1;
            this.TBL_CompletedTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.TBL_CompletedTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TBL_CompletedTasks.Controls.Add(TSC_TestDone, 0, 1);
            this.TBL_CompletedTasks.Dock = System.Windows.Forms.DockStyle.Top;
            this.TBL_CompletedTasks.Location = new System.Drawing.Point(3, 4);
            this.TBL_CompletedTasks.Name = "TBL_CompletedTasks";
            this.TBL_CompletedTasks.RowCount = 2;
            this.TBL_CompletedTasks.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.TBL_CompletedTasks.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.TBL_CompletedTasks.Size = new System.Drawing.Size(835, 203);
            this.TBL_CompletedTasks.TabIndex = 0;
            // 
            // TSC_TestActive
            // 
            TSC_TestActive.AutoSize = true;
            TSC_TestActive.Dock = System.Windows.Forms.DockStyle.Fill;
            TSC_TestActive.End = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            TSC_TestActive.Location = new System.Drawing.Point(3, 3);
            TSC_TestActive.MaximumSize = new System.Drawing.Size(13333, 197);
            TSC_TestActive.MinimumSize = new System.Drawing.Size(633, 197);
            TSC_TestActive.Name = "TSC_TestActive";
            TSC_TestActive.Size = new System.Drawing.Size(829, 197);
            TSC_TestActive.Start = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            TSC_TestActive.TabIndex = 0;
            taskItem3.CompletedAt = null;
            taskItem3.Description = null;
            taskItem3.EndDate = new System.DateTime(((long)(0)));
            taskItem3.Id = new System.Guid("603193e6-9d0e-4ac0-a9bc-45de37225199");
            taskItem3.Precision = 3;
            taskItem3.ShowInTray = false;
            taskItem3.StartDate = new System.DateTime(((long)(0)));
            taskItem3.Title = null;
            taskItem3.UserId = new System.Guid("00000000-0000-0000-0000-000000000000");
            TSC_TestActive.Task = taskItem3;
            TSC_TestActive.Title = "";
            // 
            // TSC_TestDone
            // 
            TSC_TestDone.AutoSize = true;
            TSC_TestDone.Dock = System.Windows.Forms.DockStyle.Fill;
            TSC_TestDone.End = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            TSC_TestDone.Location = new System.Drawing.Point(3, 3);
            TSC_TestDone.MaximumSize = new System.Drawing.Size(13333, 197);
            TSC_TestDone.MinimumSize = new System.Drawing.Size(633, 197);
            TSC_TestDone.Name = "TSC_TestDone";
            TSC_TestDone.Size = new System.Drawing.Size(829, 197);
            TSC_TestDone.Start = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            TSC_TestDone.TabIndex = 0;
            taskItem4.CompletedAt = null;
            taskItem4.Description = null;
            taskItem4.EndDate = new System.DateTime(((long)(0)));
            taskItem4.Id = new System.Guid("603193e6-9d0e-4ac0-a9bc-45de37225199");
            taskItem4.Precision = 3;
            taskItem4.ShowInTray = false;
            taskItem4.StartDate = new System.DateTime(((long)(0)));
            taskItem4.Title = null;
            taskItem4.UserId = new System.Guid("00000000-0000-0000-0000-000000000000");
            TSC_TestDone.Task = taskItem4;
            TSC_TestDone.Title = "";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(849, 543);
            this.Controls.Add(this.TabControl);
            this.Controls.Add(this.TopPanel);
            this.Controls.Add(this.BottomPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(780, 590);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Task Progresser";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.MainContextMenu.ResumeLayout(false);
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            this.BottomPanel.ResumeLayout(false);
            this.BottomPanel.PerformLayout();
            this.TabControl.ResumeLayout(false);
            this.TabPage_Active.ResumeLayout(false);
            this.TabPage_Completed.ResumeLayout(false);
            PNL_ActiveTasks.ResumeLayout(false);
            PNL_ActiveTasks.PerformLayout();
            this.TBL_ActiveTasks.ResumeLayout(false);
            this.TBL_ActiveTasks.PerformLayout();
            PNL_CompletedTasks.ResumeLayout(false);
            PNL_CompletedTasks.PerformLayout();
            this.TBL_CompletedTasks.ResumeLayout(false);
            this.TBL_CompletedTasks.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.NotifyIcon MainIcon;
        private System.Windows.Forms.ContextMenuStrip MainContextMenu;
        private System.Windows.Forms.Panel TopPanel;
        private System.Windows.Forms.Label Label_CurrentDateTime;
        private System.Windows.Forms.Button BTN_Add;
        private System.Windows.Forms.Panel BottomPanel;
        private System.Windows.Forms.Label LBL_UsernameTitle;
        private System.Windows.Forms.TabControl TabControl;
        private System.Windows.Forms.TabPage TabPage_Active;
        private System.Windows.Forms.TabPage TabPage_Completed;
        private System.Windows.Forms.Button BTN_Logout;
        private System.Windows.Forms.Label LBL_Username;
        private System.Windows.Forms.Button BTN_Update;
        private System.Windows.Forms.Button BTN_Statistics;
        private System.Windows.Forms.TableLayoutPanel TBL_ActiveTasks;
        private System.Windows.Forms.TableLayoutPanel TBL_CompletedTasks;
    }
}
