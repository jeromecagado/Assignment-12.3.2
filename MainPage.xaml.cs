using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace Assignment_12._3._2
 
{
    public partial class MainPage : ContentPage
    {
        private readonly Data.LFCPlayerDataContext _context;
        public ObservableCollection<Models.LiverpoolPlayer> LiverpoolPlayers { get; set; }

        public MainPage(Data.LFCPlayerDataContext dataContext)
        {
            InitializeComponent();
            _context = dataContext;
            LiverpoolPlayers = new ObservableCollection<Models.LiverpoolPlayer>();
            BindingContext = this;
            LoadPlayers();
        }

        private async void LoadPlayers()
        {
            try
            {
                await _context.Database.EnsureCreatedAsync();
                var players = await _context.LiverpoolPlayers.ToListAsync();
                foreach (var player in players)
                {
                    LiverpoolPlayers.Add(player);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred while loading players: {ex.Message}", "OK");
            }
        }

        private async void OnAddPlayerClicked(object sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(txtName.Text))
            {
                try
                {
                    var newPlayer = new Models.LiverpoolPlayer { Name = txtName.Text };
                    _context.LiverpoolPlayers.Add(newPlayer);
                    await _context.SaveChangesAsync();
                    LiverpoolPlayers.Add(newPlayer);
                    txtName.Text = string.Empty;
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
            }
        }

        private async void OnEditPlayerClicked(object sender, EventArgs e)
        {
            if(sender is Button button && button.CommandParameter is Models.LiverpoolPlayer liverpoolPlayer)
            {
                string newName = await DisplayPromptAsync("Edit User", "Enter new player name:", initialValue: liverpoolPlayer.Name);
                if (!string.IsNullOrWhiteSpace(newName) && newName != liverpoolPlayer.Name)
                {
                    try
                    {
                        liverpoolPlayer.Name = newName;
                        _context.LiverpoolPlayers.Update(liverpoolPlayer);
                        await _context.SaveChangesAsync();
                        var index = LiverpoolPlayers.IndexOf(liverpoolPlayer);
                        if (index >= 0)
                        {
                            LiverpoolPlayers[index] = liverpoolPlayer;
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", ex.Message, "OK");
                    }
                }
            }
        }

        private async void OnDeletePlayerClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Models.LiverpoolPlayer liverpoolPlayer)
            {
                bool confirm = await DisplayAlert("Confirm", $"Are you sure you want to delete player {liverpoolPlayer.Name}?", "Yes", "No");
                if (!confirm) return;
                try
                {
                    _context.LiverpoolPlayers.Remove(liverpoolPlayer);
                    await _context.SaveChangesAsync();
                    LiverpoolPlayers.Remove(liverpoolPlayer); // refresh
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
            }
        }
    }

}
