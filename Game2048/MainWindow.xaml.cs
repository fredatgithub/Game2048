using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Game2048
{
  /// <summary>
  /// Logique d'interaction pour MainWindow.xaml
  /// </summary>
  public partial class MainWindow : Window
  {
    private const int GridSize = 4;

    private readonly int[,] _board = new int[GridSize, GridSize];
    private readonly Random _random = new Random();
    private readonly Border[,] _cellBorders;
    private readonly TextBlock[,] _cellTexts;

    private int _score;
    private int _bestScore;
    private bool _hasReachedMilestone;
    private int _lastMilestone;

    public MainWindow()
    {
      InitializeComponent();
      Title = string.Format(
        CultureInfo.InvariantCulture,
        "Game 2048 v{0}",
        typeof(MainWindow).Assembly.GetName().Version);
      RestoreWindowBounds();

      _cellBorders = new[,]
      {
        { CellBorder00, CellBorder01, CellBorder02, CellBorder03 },
        { CellBorder10, CellBorder11, CellBorder12, CellBorder13 },
        { CellBorder20, CellBorder21, CellBorder22, CellBorder23 },
        { CellBorder30, CellBorder31, CellBorder32, CellBorder33 }
      };

      _cellTexts = new[,]
      {
        { CellText00, CellText01, CellText02, CellText03 },
        { CellText10, CellText11, CellText12, CellText13 },
        { CellText20, CellText21, CellText22, CellText23 },
        { CellText30, CellText31, CellText32, CellText33 }
      };

      LoadBestScore();
      StartNewGame();
    }

    private void NewGameButton_Click(object sender, RoutedEventArgs e)
    {
      StartNewGame();
    }

    private void Window_Closing(object sender, CancelEventArgs e)
    {
      try
      {
        SaveWindowBounds();
      }
      catch (ConfigurationErrorsException exception)
      {
        MessageBox.Show(
          "Impossible d'enregistrer la taille et la position de la fenêtre : " + exception.Message,
          "Erreur d'enregistrement",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }
      catch (IOException exception)
      {
        MessageBox.Show(
          "Impossible d'enregistrer la taille et la position de la fenêtre : " + exception.Message,
          "Erreur d'enregistrement",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }
      catch (UnauthorizedAccessException exception)
      {
        MessageBox.Show(
          "Impossible d'enregistrer la taille et la position de la fenêtre : " + exception.Message,
          "Erreur d'enregistrement",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }

      var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "2028-HighScores.txt");

      try
      {
        var scores = ReadHighScores(filePath);

        scores.Add(new HighScore { PlayerName = GetCurrentPlayerName(), Score = _score });
        var topScores = scores
          .OrderByDescending(highScore => highScore.Score)
          .Take(10)
          .Select(highScore => string.Format(
            CultureInfo.InvariantCulture,
            "{0}\t{1}",
            highScore.Score,
            highScore.PlayerName));

        File.WriteAllLines(filePath, topScores);
      }
      catch (IOException exception)
      {
        MessageBox.Show(
          "Impossible d'enregistrer les meilleurs scores : " + exception.Message,
          "Erreur d'enregistrement",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }
      catch (UnauthorizedAccessException exception)
      {
        MessageBox.Show(
          "Impossible d'enregistrer les meilleurs scores : " + exception.Message,
          "Erreur d'enregistrement",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }
    }

    private void LoadBestScore()
    {
      var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "2028-HighScores.txt");

      try
      {
        var bestScore = ReadHighScores(filePath)
          .OrderByDescending(highScore => highScore.Score)
          .FirstOrDefault();

        if (bestScore != null)
        {
          _bestScore = bestScore.Score;
          BestScorePlayerTextBlock.Text = bestScore.PlayerName;
        }
      }
      catch (IOException exception)
      {
        MessageBox.Show(
          "Impossible de charger le meilleur score : " + exception.Message,
          "Erreur de lecture",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }
      catch (UnauthorizedAccessException exception)
      {
        MessageBox.Show(
          "Impossible de charger le meilleur score : " + exception.Message,
          "Erreur de lecture",
          MessageBoxButton.OK,
          MessageBoxImage.Error);
      }
    }

    private static List<HighScore> ReadHighScores(string filePath)
    {
      var scores = new List<HighScore>();
      if (!File.Exists(filePath))
      {
        return scores;
      }

      foreach (var line in File.ReadAllLines(filePath))
      {
        var separatorIndex = line.IndexOf('\t');
        int score;

        if (separatorIndex <= 0 ||
            !int.TryParse(line.Substring(0, separatorIndex), NumberStyles.Integer, CultureInfo.InvariantCulture, out score) ||
            score < 0)
        {
          continue;
        }

        var playerName = line.Substring(separatorIndex + 1);
        if (!string.IsNullOrWhiteSpace(playerName))
        {
          scores.Add(new HighScore { PlayerName = playerName, Score = score });
        }
      }

      return scores;
    }

    private string GetCurrentPlayerName()
    {
      var playerName = PlayerNameTextBox.Text.Trim()
        .Replace('\t', ' ')
        .Replace('\r', ' ')
        .Replace('\n', ' ');

      return string.IsNullOrWhiteSpace(playerName) ? "Anonyme" : playerName;
    }

    private void RestoreWindowBounds()
    {
      var settings = Properties.Settings.Default;
      var left = settings.WindowLeft;
      var top = settings.WindowTop;
      var width = settings.WindowWidth;
      var height = settings.WindowHeight;

      var isValidBounds =
        !double.IsNaN(left) && !double.IsInfinity(left) &&
        !double.IsNaN(top) && !double.IsInfinity(top) &&
        !double.IsNaN(width) && !double.IsInfinity(width) && width >= MinWidth &&
        !double.IsNaN(height) && !double.IsInfinity(height) && height >= MinHeight;

      if (isValidBounds)
      {
        var savedBounds = new Rect(left, top, width, height);
        var virtualScreenBounds = new Rect(
          SystemParameters.VirtualScreenLeft,
          SystemParameters.VirtualScreenTop,
          SystemParameters.VirtualScreenWidth,
          SystemParameters.VirtualScreenHeight);

        if (savedBounds.IntersectsWith(virtualScreenBounds))
        {
          Left = left;
          Top = top;
          Width = width;
          Height = height;
        }
      }

      if (settings.WindowMaximized)
      {
        WindowState = WindowState.Maximized;
      }
    }

    private void SaveWindowBounds()
    {
      var bounds = WindowState == WindowState.Normal
        ? new Rect(Left, Top, ActualWidth, ActualHeight)
        : RestoreBounds;
      var settings = Properties.Settings.Default;

      settings.WindowLeft = bounds.Left;
      settings.WindowTop = bounds.Top;
      settings.WindowWidth = bounds.Width;
      settings.WindowHeight = bounds.Height;
      settings.WindowMaximized = WindowState == WindowState.Maximized;
      settings.Save();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
      bool moved;

      switch (e.Key)
      {
        case Key.Left:
          moved = MoveLeft();
          break;
        case Key.Right:
          moved = MoveRight();
          break;
        case Key.Up:
          moved = MoveUp();
          break;
        case Key.Down:
          moved = MoveDown();
          break;
        default:
          return;
      }

      e.Handled = true;
      if (!moved)
      {
        return;
      }

      AddRandomTile();
      RefreshBoard();
      UpdateGameState();
    }

    private void StartNewGame()
    {
      Array.Clear(_board, 0, _board.Length);
      _score = 0;
      _hasReachedMilestone = false;
      _lastMilestone = 0;

      AddRandomTile();
      AddRandomTile();
      RefreshBoard();
      StatusTextBlock.Text = "Fusionnez jusqu'a 2048 !";
      Focus();
    }

    private void AddRandomTile()
    {
      var emptyCells = new List<Tuple<int, int>>();

      for (int row = 0; row < GridSize; row++)
      {
        for (int column = 0; column < GridSize; column++)
        {
          if (_board[row, column] == 0)
          {
            emptyCells.Add(Tuple.Create(row, column));
          }
        }
      }

      if (emptyCells.Count == 0)
      {
        return;
      }

      var selectedCell = emptyCells[_random.Next(emptyCells.Count)];
      _board[selectedCell.Item1, selectedCell.Item2] = _random.Next(10) == 0 ? 4 : 2;
    }

    private bool MoveLeft()
    {
      var moved = false;

      for (int row = 0; row < GridSize; row++)
      {
        var line = new int[GridSize];

        for (int column = 0; column < GridSize; column++)
        {
          line[column] = _board[row, column];
        }

        if (MergeLine(line))
        {
          moved = true;
        }

        for (int column = 0; column < GridSize; column++)
        {
          _board[row, column] = line[column];
        }
      }

      return moved;
    }

    private bool MoveRight()
    {
      var moved = false;

      for (int row = 0; row < GridSize; row++)
      {
        var line = new int[GridSize];

        for (int column = 0; column < GridSize; column++)
        {
          line[column] = _board[row, GridSize - 1 - column];
        }

        if (MergeLine(line))
        {
          moved = true;
        }

        for (int column = 0; column < GridSize; column++)
        {
          _board[row, GridSize - 1 - column] = line[column];
        }
      }

      return moved;
    }

    private bool MoveUp()
    {
      var moved = false;

      for (int column = 0; column < GridSize; column++)
      {
        var line = new int[GridSize];

        for (int row = 0; row < GridSize; row++)
        {
          line[row] = _board[row, column];
        }

        if (MergeLine(line))
        {
          moved = true;
        }

        for (int row = 0; row < GridSize; row++)
        {
          _board[row, column] = line[row];
        }
      }

      return moved;
    }

    private bool MoveDown()
    {
      var moved = false;

      for (int column = 0; column < GridSize; column++)
      {
        var line = new int[GridSize];

        for (int row = 0; row < GridSize; row++)
        {
          line[row] = _board[GridSize - 1 - row, column];
        }

        if (MergeLine(line))
        {
          moved = true;
        }

        for (int row = 0; row < GridSize; row++)
        {
          _board[GridSize - 1 - row, column] = line[row];
        }
      }

      return moved;
    }

    private bool MergeLine(int[] line)
    {
      var originalLine = (int[])line.Clone();
      var compacted = new List<int>(GridSize);

      for (int index = 0; index < line.Length; index++)
      {
        if (line[index] != 0)
        {
          compacted.Add(line[index]);
        }
      }

      var merged = new List<int>(GridSize);
      var currentIndex = 0;

      while (currentIndex < compacted.Count)
      {
        if (currentIndex < compacted.Count - 1 && compacted[currentIndex] == compacted[currentIndex + 1])
        {
          var mergedValue = compacted[currentIndex] * 2;
          merged.Add(mergedValue);
          _score += mergedValue;

          if (_score > _bestScore)
          {
            _bestScore = _score;
            BestScorePlayerTextBlock.Text = GetCurrentPlayerName();
          }

          if (mergedValue >= 2048)
          {
            _hasReachedMilestone = true;
            _lastMilestone = Math.Max(_lastMilestone, mergedValue);
          }

          currentIndex += 2;
        }
        else
        {
          merged.Add(compacted[currentIndex]);
          currentIndex++;
        }
      }

      while (merged.Count < GridSize)
      {
        merged.Add(0);
      }

      for (int index = 0; index < GridSize; index++)
      {
        line[index] = merged[index];
      }

      for (int index = 0; index < GridSize; index++)
      {
        if (line[index] != originalLine[index])
        {
          return true;
        }
      }

      return false;
    }

    private void RefreshBoard()
    {
      ScoreTextBlock.Text = _score.ToString();
      BestScoreTextBlock.Text = _bestScore.ToString();

      for (int row = 0; row < GridSize; row++)
      {
        for (int column = 0; column < GridSize; column++)
        {
          var value = _board[row, column];
          var border = _cellBorders[row, column];
          var textBlock = _cellTexts[row, column];

          border.Background = CreateBrush(GetTileBackground(value));
          textBlock.Text = value == 0 ? string.Empty : value.ToString();
          textBlock.Foreground = CreateBrush(GetTileForeground(value));
          textBlock.FontSize = GetFontSize(value);
        }
      }
    }

    private void UpdateGameState()
    {
      if (_hasReachedMilestone)
      {
        var nextMilestone = (long)_lastMilestone * 2;
        StatusTextBlock.Text = string.Format(
          CultureInfo.InvariantCulture,
          "Félicitations ! {0} atteint. Prochain objectif : {1} (x2) !",
          _lastMilestone,
          nextMilestone);
        _hasReachedMilestone = false;
        _lastMilestone = 0;
        return;
      }

      StatusTextBlock.Text = CanMove()
        ? "Continuez, la grille est encore ouverte."
        : "Fin de partie";
    }

    private bool CanMove()
    {
      for (int row = 0; row < GridSize; row++)
      {
        for (int column = 0; column < GridSize; column++)
        {
          if (_board[row, column] == 0)
          {
            return true;
          }

          if (column < GridSize - 1 && _board[row, column] == _board[row, column + 1])
          {
            return true;
          }

          if (row < GridSize - 1 && _board[row, column] == _board[row + 1, column])
          {
            return true;
          }
        }
      }

      return false;
    }

    private static Color GetTileBackground(int value)
    {
      switch (value)
      {
        case 0:
          return (Color)ColorConverter.ConvertFromString("#CDC1B4");
        case 2:
          return (Color)ColorConverter.ConvertFromString("#EEE4DA");
        case 4:
          return (Color)ColorConverter.ConvertFromString("#EDE0C8");
        case 8:
          return (Color)ColorConverter.ConvertFromString("#F2B179");
        case 16:
          return (Color)ColorConverter.ConvertFromString("#F59563");
        case 32:
          return (Color)ColorConverter.ConvertFromString("#F67C5F");
        case 64:
          return (Color)ColorConverter.ConvertFromString("#F65E3B");
        case 128:
          return (Color)ColorConverter.ConvertFromString("#EDCF72");
        case 256:
          return (Color)ColorConverter.ConvertFromString("#EDCC61");
        case 512:
          return (Color)ColorConverter.ConvertFromString("#EDC850");
        case 1024:
          return (Color)ColorConverter.ConvertFromString("#EDC53F");
        case 2048:
          return (Color)ColorConverter.ConvertFromString("#EDC22E");
        case 4096:
          return (Color)ColorConverter.ConvertFromString("#3C3A32");
        case 8192:
          return (Color)ColorConverter.ConvertFromString("#3C3A32");
        case 16384:
          return (Color)ColorConverter.ConvertFromString("#3C3A32");
        case 32768:
          return (Color)ColorConverter.ConvertFromString("#3C3A32");
        default:
          return (Color)ColorConverter.ConvertFromString("#3C3A32");
      }
    }

    private static Color GetTileForeground(int value)
    {
      return value <= 4 ? (Color)ColorConverter.ConvertFromString("#776E65") : Colors.White;
    }

    private static double GetFontSize(int value)
    {
      if (value < 128)
      {
        return 32;
      }

      if (value < 1024)
      {
        return 28;
      }

      return 24;
    }

    private static SolidColorBrush CreateBrush(Color color)
    {
      return new SolidColorBrush(color);
    }

    private sealed class HighScore
    {
      public string PlayerName { get; set; }
      public int Score { get; set; }
    }
  }
}
