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

		/*/// <summary>
		/// Возвращает true, если для данного экземпляра доступна запись результатов в аккаунт Google
		/// </summary>
		public bool IsLoggedIn
			{
			get
				{
				return isLoggedIn;
				}
			}*/
		
		// Валидаторы доступа к аккаунту
		private bool isLoggedIn = false;
		private bool isLogInChecked = false;

		// Дескрипторы записи статистики
		private const string PGPEvent = "UpdateScore";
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
			/*var authResult = await signInClient.IsAuthenticated ().AsTask<AuthenticationResult> ();*/
			bool tried = false;

		retryAuth:
			AuthenticationResult authResult = await signInClient.IsAuthenticated ().AsAsync<AuthenticationResult> ();
			if (authResult == null)
				/*{
				RDInterface.ShowBalloon ("GPG is unavailable [point 1]", true);*/
				return;
			/*}*/

			if (authResult.IsAuthenticated)
				{
				// Инициализация доступа
				isLoggedIn = true;
				leaderboardsClient = PlayGames.GetLeaderboardsClient (activity);
				gameStatsClient = PlayGames.GetGameStatsClient (activity);

				// Успешно
				/*RDInterface.ShowBalloon ("Logged in GPG [point 5]", true);*/
				return;
				}
			/*else*/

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
				/*{
				RDInterface.ShowBalloon ("GPG is unavailable [point 3]", true);*/
				return;
			/*}*/

			uint[] score = SudokuArrayMath.GetScore ();
			if (score == null)
				return;

			PlayerGameEvent.Builder pgeb = new PlayerGameEvent.Builder (PGPEvent);

#if true
			// !!! Временный вариант
			pgeb.AddProperty (StoredFields.TotalScore.ToString (), score[0].ToString ());
#else
			for (StoredFields i = 0; i < StoredFields._Size_; i++)
				{
				switch (i)
					{
					case StoredFields._Unused1_:
					case StoredFields._Unused2_:
						continue;
					}

				pgeb.AddProperty (i.ToString (), (long)score[(int)i]);
				}
#endif

			gameStatsClient.RecordEvent (pgeb.Build ());
			gameStatsClient.RequestEventsUpload ();
			/*gameStatsClient.RequestEventsUpload ();
			RDInterface.ShowBalloon ("Results sent to GPG [point 4]", true);*/
			}

#endif
		}
	}
