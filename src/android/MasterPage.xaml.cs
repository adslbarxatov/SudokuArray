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
		
		// Валидаторы доступа к аккаунту
		private bool isLoggedIn = false;
		private bool isLogInChecked = false;

		// Дескрипторы записи статистики
		private const string PGPEvent = "UpdateScore2212";
		private ILeaderboardsClient leaderboardsClient;
		private IGameStatsClient gameStatsClient;

#if ENABLE_GPG

		// Проверка доступа к аккаунту Google
		protected override void OnAppearing ()
			{
			base.OnAppearing ();

			if (SudokuArrayMath.SendToGooglePlayGames && !isLogInChecked && !isLoggedIn)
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
				switch (i)
					{
					// Не используются
					case StoredFields._Unused1_:
					case StoredFields._Unused2_:
						continue;

					case StoredFields.TotalScore:
					case StoredFields.WinsEasy:
					case StoredFields.WinsMedium:
					case StoredFields.WinsHard:
					case StoredFields.ChainEasy:
					case StoredFields.ChainMedium:
					case StoredFields.ChainHard:
					case StoredFields.TimeEasy:
					case StoredFields.TimeMedium:
					case StoredFields.TimeHard:
						break;

					// !!! Временный вариант
					default:
						continue;
					}

				pgeb.AddProperty (i.ToString (), (long)score[(int)i]);
				}

			gameStatsClient.RecordEvent (pgeb.Build ());
			gameStatsClient.RequestEventsUpload ();
			}

#endif
		}
	}
