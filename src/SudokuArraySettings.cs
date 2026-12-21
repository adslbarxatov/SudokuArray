using System;
using System.Windows.Forms;

namespace RD_AAOW
	{
	/// <summary>
	/// Класс описывает главную форму программы
	/// </summary>
	public partial class SudokuArraySettings: Form
		{
		/// <summary>
		/// Конструктор. Запускает главную форму
		/// </summary>
		public SudokuArraySettings ()
			{
			// Инициализация
			InitializeComponent ();
			RDGenerics.LoadWindowDimensions (this);
			this.Text = RDLocale.GetText ("MSettings_MParameters").Replace ("&", "");

			AcceptButton = BApply;
			RDLocale.SetDefaultControlText (BApply, RDLDefaultTexts.Button_Apply);
			CancelButton = BCancel;
			RDLocale.SetDefaultControlText (BCancel, RDLDefaultTexts.Button_Cancel);

			// Загрузка значений
			RDLocale.SetControlText (AppModeFlag);
			AppModeFlag.Checked = SudokuArrayMath.AppModeIsGame;

			RDLocale.SetControlText (CellsAppearanceLabel);
			string[] appearances = SudokuArrayMath.CellsAppearancesNames;
			for (int i = 0; i < appearances.Length; i++)
				AppearanceCombo.Items.Add (appearances[i]);
			AppearanceCombo.SelectedIndex = (int)SudokuArrayMath.CellsAppearance;

			RDLocale.SetControlText (ColorSchemeLabel);
			string[] colorSchemes = SudokuArrayMath.ColorSchemesNames;
			for (int i = 0; i < colorSchemes.Length; i++)
				ColorCombo.Items.Add (colorSchemes[i]);
			ColorCombo.SelectedIndex = (int)SudokuArrayMath.ColorScheme;

			RDLocale.SetControlText (HighlightLabel);
			for (int i = 0; i < 3; i++)
				HighlightCombo.Items.Add (RDLocale.GetText ("MHighlight" + i.ToString ()));
			HighlightCombo.SelectedIndex = (int)SudokuArrayMath.HighlightType;

			RDLocale.SetControlText (ShowFreeDigitsFlag);
			ShowFreeDigitsFlag.Checked = SudokuArrayMath.ShowFreeDigitsFlag;

			RDLocale.SetControlText (ShowStatsOnWinFlag);
			ShowStatsOnWinFlag.Checked = SudokuArrayMath.ShowStatsOnWinFlag;

			// Запуск
			this.ShowDialog ();
			}

		// Закрытие окна
		private void SudokuArraySettings_FormClosing (object sender, FormClosingEventArgs e)
			{
			RDGenerics.SaveWindowDimensions (this);
			}

		// Применение или отмена настроек
		private void BApply_Click (object sender, EventArgs e)
			{
			SudokuArrayMath.AppModeIsGame = AppModeFlag.Checked;
			SudokuArrayMath.CellsAppearance = (uint)AppearanceCombo.SelectedIndex;
			SudokuArrayMath.ColorScheme = (uint)ColorCombo.SelectedIndex;
			SudokuArrayMath.HighlightType = (HighlightTypes)HighlightCombo.SelectedIndex;
			SudokuArrayMath.ShowFreeDigitsFlag = ShowFreeDigitsFlag.Checked;
			SudokuArrayMath.ShowStatsOnWinFlag = ShowStatsOnWinFlag.Checked;

			this.Close ();
			}

		private void BCancel_Click (object sender, EventArgs e)
			{
			this.Close ();
			}
		}
	}
