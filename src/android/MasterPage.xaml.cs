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

		/// <summary>
		/// Возвращает true, если для данного экземпляра доступна запись результатов в аккаунт Google
		/// </summary>
		public bool IsLoggedIn
			{
			get
				{
				return isLoggedIn;
				}
			}
		private bool isLoggedIn = false;

		private bool isLogInChecked = false;
		private ILeaderboardsClient leaderboardsClient;
		private IGameStatsClient gameStatsClient;

#if ENABLE_GPG

		// Проверка доступа к аккаунту Google
		protected override void OnAppearing ()
			{
			base.OnAppearing ();

			if (!isLogInChecked && !isLoggedIn)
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
			AuthenticationResult authResult = await signInClient.IsAuthenticated ().AsAsync<AuthenticationResult> ();
			if (authResult == null)
				return;

			if (authResult.IsAuthenticated)
				{
				isLoggedIn = true;
				leaderboardsClient = PlayGames.GetLeaderboardsClient (Platform.CurrentActivity);
				gameStatsClient = PlayGames.GetGameStatsClient (Platform.CurrentActivity);
				}
			else
				{
				// Пока не будем использовать signInClient.SignIn ()
				await signInClient.SignIn ();
				}
			}

		/// <summary>
		/// Метод отправляет указанное значение на сервер Google для формирования карточки игрока
		/// </summary>
		/// <param name="Field">Поле статистики</param>
		/// <param name="Value">Значение поля</param>
		public void SendScoreToGoogle (StoredFields Field, string Value)
			{
			if (!isLoggedIn)
				return;

			PlayerGameEvent.Builder pb = new PlayerGameEvent.Builder ("UpdateScore");
			pb.AddProperty (Field.ToString (), Value);

			gameStatsClient.RecordEvent (pb.Build ());
			}

#endif
		}
	}
