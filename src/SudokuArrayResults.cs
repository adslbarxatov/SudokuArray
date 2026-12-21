using System;
using System.Windows.Forms;

namespace RD_AAOW
	{
	/// <summary>
	/// Класс описывает главную форму программы
	/// </summary>
	public partial class SudokuArrayResults: Form
		{
		/// <summary>
		/// Конструктор. Запускает главную форму
		/// </summary>
		/// <param name="AsWin">Флаг отображения окна в режиме победы</param>
		public SudokuArrayResults (bool AsWin)
			{
			// Инициализация
			InitializeComponent ();
			RDGenerics.LoadWindowDimensions (this);

			AcceptButton = BApply;
			RDLocale.SetDefaultControlText (BApply, RDLDefaultTexts.Button_OK);
			this.Text = AsWin ? RDLocale.GetText ("SolvedText") : RDLocale.GetText ("StatsText");

			// Результаты
			string[] stats = SudokuArrayMath.GetStatsValues ();

			ScoresField.Text = stats[0];
			AchievementsField.Text = stats[1];

			// Запуск
			this.ShowDialog ();
			}

		// Закрытие окна
		private void SudokuArrayResults_FormClosing (object sender, FormClosingEventArgs e)
			{
			RDGenerics.SaveWindowDimensions (this);
			}

		// Применение или отмена настроек
		private void BApply_Click (object sender, EventArgs e)
			{
			this.Close ();
			}

		// Отправка в буфер обмена
		private void ScoresField_Click (object sender, EventArgs e)
			{
			Button b = (Button)sender;
			RDGenerics.SendToClipboard (b.Text, true);
			}
		}
	}
