using Android.App;
using Android.Gms.Extensions;
using Android.Gms.Games;
using Android.Gms.Games.PlayerGameEvent;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace RD_AAOW
	{
	/// <summary>
	/// Класс описывает главный макет приложения
	/// </summary>
	public partial class MasterPage: NavigationPage
		{
		/// <summary>
		/// Конструктор. Создаёт макет приложения
		/// </summary>
		public MasterPage ()
			{
			InitializeComponent ();
			}

#if ENABLE_GPG

		// Валидаторы доступа к аккаунту
		private bool isLoggedIn = false;
		private bool isLogInChecked = false;

		// Ссылки на схему данных в GPG
		private const string PGPEventScore = "UpdateScore2612";
		private const string PGPEventHonor = "UpdateHonor2612";
		private static string[] lbIDs = [
			"CgkIxei2rM4OEAIQEg",	// Total score
			"CgkIxei2rM4OEAIQEw",	// Wins
			"CgkIxei2rM4OEAIQFA",
			"CgkIxei2rM4OEAIQFQ",
			"",						// Unused
			"",
			"",						// Chains
			"",
			"",
			"CgkIxei2rM4OEAIQHA",	// Time
			"CgkIxei2rM4OEAIQHQ",
			"CgkIxei2rM4OEAIQHg",
			"",						// Unused
			"",
			"",						// TotalChecks
			"CgkIxei2rM4OEAIQFw",	// CorrectChecks
			"CgkIxei2rM4OEAIQRA",	// Achi *OrLess
			"CgkIxei2rM4OEAIQRQ",
			"CgkIxei2rM4OEAIQRg",
			"CgkIxei2rM4OEAIQRw",	// Achi NoMistakes
			"CgkIxei2rM4OEAIQSA",
			"CgkIxei2rM4OEAIQSQ",
			"CgkIxei2rM4OEAIQSg",	// Achi OneMove
			"CgkIxei2rM4OEAIQSw",
			"CgkIxei2rM4OEAIQTA",
			""						// Generation rounds
			];

		// Дескрипторы записи статистики
		private ILeaderboardsClient leaderboardsClient;
		private IGameStatsClient gameStatsClient;

		// Проверка доступа к аккаунту Google
		protected override void OnAppearing ()
			{
			base.OnAppearing ();

			if (isLogInChecked || !SudokuArrayMath.SendToGooglePlayGames ||
				SudokuArrayMath.StatsSendingLockdown || isLoggedIn)
				return;

			// Запускаем без await, чтобы не тормозить рендеринг страницы
			isLogInChecked = true;
			_ = InitializeGooglePlayGamesAsync ();
			}

		private async Task InitializeGooglePlayGamesAsync ()
			{
			// Даем интерфейсу MAUI полностью отрисоваться перед обращением к Google Play
			await Task.Delay (500);

			// Получение объекта аутентификации
			Activity activity = Platform.CurrentActivity;
			if (activity == null)
				return;

			IGamesSignInClient signInClient = PlayGames.GetGamesSignInClient (activity);

			// Обращение
			bool tried = false;

		retryAuth:
			AuthenticationResult authResult = await signInClient.IsAuthenticated ().AsAsync<AuthenticationResult> ();
			if (authResult == null)
				return;

			if (authResult.IsAuthenticated)
				{
				// Инициализация доступа
				isLoggedIn = true;
				leaderboardsClient = PlayGames.GetLeaderboardsClient (activity);
				gameStatsClient = PlayGames.GetGameStatsClient (activity);

				// Успешно
				return;
				}

			// Попытка ручного входа в аккаунт через штатный интерфейс GPG
			if (!tried)
				{
				await signInClient.SignIn ();

				tried = true;
				goto retryAuth;
				}

			// Логин не удался – функция отключена
			RDInterface.ShowBalloon ("Google Play Games account is unavailable", true);
			}

		/// <summary>
		/// Метод блокирует отправку данных в аккаунт GPG в текущей сессии
		/// </summary>
		public void LockdownGPGSending ()
			{
			isLoggedIn = false;
			}

		/// <summary>
		/// Метод отправляет результаты игры в аккаунт Google Play Games
		/// </summary>
		public void SendScoreToGoogle ()
			{
			// Защита
			if (!isLoggedIn)
				return;

			uint[] score = SudokuArrayMath.GetScore ();
			if (score == null)
				return;

			// Событие, связанное с очками
			PlayerGameEvent.Builder pgeb = new PlayerGameEvent.Builder (PGPEventScore);

			for (StoredFields i = 0; i < StoredFields._Size_; i++)
				{
				// Защита от посторонних значений
				int idx = (int)i;
				if ((score[idx] == 0) || (score[idx] == uint.MaxValue))
					continue;

				switch (i)
					{
					// Не используются
					case StoredFields._Unused1_:
					case StoredFields._Unused2_:
					case StoredFields._Unused3_:
					case StoredFields._Unused4_:

					// Объединено с полем TotalChecks
					case StoredFields.TotalChecks:

					// Остальное (неучтённое)
					default:
						continue;

					// Статистика и таблицы лидеров
					case StoredFields.TotalScore:
					case StoredFields.WinsEasy:
					case StoredFields.WinsMedium:
					case StoredFields.WinsHard:
						pgeb.AddProperty (i.ToString (), (long)score[idx]);
						leaderboardsClient.SubmitScore (lbIDs[idx], (long)score[idx]);
						break;

					case StoredFields.CorrectChecks:
						double v = (double)score[idx] / score[idx - 1];
						pgeb.AddProperty (i.ToString (), Math.Round (v, 2, MidpointRounding.ToZero));
						leaderboardsClient.SubmitScore (lbIDs[idx], (long)(v * 10000.0));
						break;

					// Только статистика
					case StoredFields.ChainEasy:
					case StoredFields.ChainMedium:
					case StoredFields.ChainHard:
					case StoredFields.GenerationRounds:
						pgeb.AddProperty (i.ToString (), (long)score[idx]);
						break;

					case StoredFields.TimeEasy:
					case StoredFields.TimeMedium:
					case StoredFields.TimeHard:
						pgeb.AddProperty (i.ToString (), (long)score[idx]);
						leaderboardsClient.SubmitScore (lbIDs[idx], (long)score[idx] * 1000);
						break;
					}
				}

			gameStatsClient.RecordEvent (pgeb.Build ());
			pgeb.Dispose ();

			pgeb = new PlayerGameEvent.Builder (PGPEventHonor);

			for (StoredFields i = 0; i < StoredFields._Size_; i++)
				{
				// Защита от посторонних значений
				int idx = (int)i;
				if ((score[idx] == 0) || (score[idx] == uint.MaxValue))
					continue;

				switch (i)
					{
					// Остальное (неучтённое)
					default:
						continue;

					// Статистика и таблицы лидеров
					case StoredFields.Achi_OneOrLess_Easy:
					case StoredFields.Achi_ThreeOrLess_Medium:
					case StoredFields.Achi_FiveOrLess_Hard:
					case StoredFields.Achi_NoMistakes_Easy:
					case StoredFields.Achi_NoMistakes_Medium:
					case StoredFields.Achi_NoMistakes_Hard:
					case StoredFields.Achi_OneMove_Easy:
					case StoredFields.Achi_OneMove_Medium:
					case StoredFields.Achi_OneMove_Hard:
						pgeb.AddProperty (i.ToString (), (long)score[idx]);
						leaderboardsClient.SubmitScore (lbIDs[idx], (long)score[idx]);
						break;
					}
				}

			gameStatsClient.RecordEvent (pgeb.Build ());
			pgeb.Dispose ();

			// Отправка
			gameStatsClient.RequestEventsUpload ();
			}

#endif
		}
	}
