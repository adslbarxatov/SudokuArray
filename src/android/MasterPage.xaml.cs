using Android.App;
using Android.Gms.Extensions;
using Android.Gms.Games;
using Android.Gms.Games.PlayerGameEvent;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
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
		private const string PGPEvent = "UpdateScore2212";
		private static string[] lbIDs = [
			"CgkIxei2rM4OEAIQEg",	// Total score
			];

		// Дескрипторы записи статистики
		private ILeaderboardsClient leaderboardsClient;
		private IGameStatsClient gameStatsClient;

		// Проверка доступа к аккаунту Google
		protected override void OnAppearing ()
			{
			base.OnAppearing ();

			if (!isLogInChecked && SudokuArrayMath.SendToGooglePlayGames && !isLoggedIn)
				{
				isLogInChecked = true;

				// Запускаем без await, чтобы не тормозить рендеринг страницы
				_ = InitializeGooglePlayGamesAsync ();
				}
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

			PlayerGameEvent.Builder pgeb = new PlayerGameEvent.Builder (PGPEvent);

			/*pgeb.AddProperty (StoredFields.TotalScore.ToString (), score[0].ToString ());*/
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
						continue;

					// Статистика и таблицы лидеров
					case StoredFields.TotalScore:
						pgeb.AddProperty (i.ToString (), (long)score[idx]);
						leaderboardsClient.SubmitScore (lbIDs[idx], (long)score[idx]);
						break;

					// Только статистика
					case StoredFields.WinsEasy:
					case StoredFields.WinsMedium:
					case StoredFields.WinsHard:
					case StoredFields.ChainEasy:
					case StoredFields.ChainMedium:
					case StoredFields.ChainHard:
					case StoredFields.TimeEasy:
					case StoredFields.TimeMedium:
					case StoredFields.TimeHard:
						pgeb.AddProperty (i.ToString (), (long)score[idx]);
						break;

					// !!! Временный вариант
					default:
						continue;
					}

				/*pgeb.AddProperty (i.ToString (), (long)score[(int)i]);*/
				}

			gameStatsClient.RecordEvent (pgeb.Build ());
			gameStatsClient.RequestEventsUpload ();
			}

#endif
		}
	}
