using System;
using System.Collections.Generic;

class Program
{
    static List<Player> players = new List<Player>();
    static List<Coach> coaches = new List<Coach>();
    static List<Match> matches = new List<Match>();

    static void Main()
    {
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n--- SPORTS MANAGEMENT SYSTEM ---");
            Console.WriteLine("1. Manage Players");
            Console.WriteLine("2. Manage Coaches");
            Console.WriteLine("3. Manage Matches");
            Console.WriteLine("4. View League Standings");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            try
            {
                choice = int.Parse(Console.ReadLine());

                if (choice == 1) PlayerMenu();
                else if (choice == 2) CoachMenu();
                else if (choice == 3) MatchMenu();
                else if (choice == 4) ShowStandings();
                else if (choice == 0) Console.WriteLine("Exiting...");
                else Console.WriteLine("Option not implemented.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static void PlayerMenu()
    {
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n--- PLAYER MANAGEMENT ---");
            Console.WriteLine("1. Add Player");
            Console.WriteLine("2. View All Players");
            Console.WriteLine("3. Update Player Stats");
            Console.WriteLine("4. Update Player Position");
            Console.WriteLine("5. Delete Player");
            Console.WriteLine("6. Search Player");
            Console.WriteLine("0. Back to Main Menu");
            Console.Write("Enter your choice: ");

            try
            {
                choice = int.Parse(Console.ReadLine());

                if (choice == 1) AddPlayer();
                else if (choice == 2) ViewAllPlayers();
                else if (choice == 3) UpdatePlayerStats();
                else if (choice == 4) UpdatePlayerPosition();
                else if (choice == 5) DeletePlayer();
                else if (choice == 6) SearchPlayer();
                else if (choice == 0) Console.WriteLine("Returning to main menu...");
                else Console.WriteLine("Option not implemented.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static void AddPlayer()
    {
        Console.Write("Enter Player Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Player Age: ");
        int age = int.Parse(Console.ReadLine());

        if (age < 0)
            throw new InvalidAgeException($"Age {age} is not valid. Age cannot be negative.");

        Console.Write("Enter Player Position: ");
        string position = Console.ReadLine();

        Console.Write("Enter Player Team: ");
        string team = Console.ReadLine();

        Player p = new Player(name, age, position, team);
        players.Add(p);

        Console.WriteLine("Player added successfully!");
    }

    static void ViewAllPlayers()
    {
        if (players.Count == 0)
        {
            Console.WriteLine("No players found.");
            return;
        }

        Console.WriteLine("\n--- All Players ---");
        int index = 1;
        foreach (Player player in players)
        {
            Console.Write($"{index}. ");
            player.ShowInfo();
            index++;
        }
    }

    static void UpdatePlayerStats()
    {
        ViewAllPlayers();
        if (players.Count == 0) return;

        Console.Write("Enter Player Number to Update Stats: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= players.Count)
        {
            Console.WriteLine("Invalid player number.");
            return;
        }

        Console.Write("Goals to add: ");
        int goals = int.Parse(Console.ReadLine());

        Console.Write("Assists to add: ");
        int assists = int.Parse(Console.ReadLine());

        Console.WriteLine("1. Add for 1 game");
        Console.WriteLine("2. Add for multiple games");
        Console.Write("Choose option: ");
        int mode = int.Parse(Console.ReadLine());

        if (mode == 1)
        {
            players[index].UpdateStats(goals, assists);
        }
        else
        {
            Console.Write("How many games? ");
            int games = int.Parse(Console.ReadLine());
            players[index].UpdateStats(goals, assists, games);
        }

        Console.WriteLine("Player stats updated successfully!");
    }

    static void UpdatePlayerPosition()
    {
        ViewAllPlayers();
        if (players.Count == 0) return;

        Console.Write("Enter Player Number to Update Position: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= players.Count)
        {
            Console.WriteLine("Invalid player number.");
            return;
        }

        Console.Write("Enter new position: ");
        string newPosition = Console.ReadLine();

        players[index].Position = newPosition;
        Console.WriteLine("Player position updated successfully!");
    }

    static void DeletePlayer()
    {
        ViewAllPlayers();
        if (players.Count == 0) return;

        Console.Write("Enter Player Number to Delete: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= players.Count)
        {
            Console.WriteLine("Invalid player number.");
            return;
        }

        Console.WriteLine($"Deleted: {players[index].Name}");
        players.RemoveAt(index);
    }

    static void SearchPlayer()
    {
        Console.Write("Enter Player Name to Search: ");
        string keyword = Console.ReadLine().ToLower();

        bool found = false;
        foreach (Player player in players)
        {
            if (player.Name.ToLower().Contains(keyword))
            {
                player.ShowInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No players found with that name.");
        }
    }

    static void CoachMenu()
    {
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n--- COACH MANAGEMENT ---");
            Console.WriteLine("1. Add Coach");
            Console.WriteLine("2. View All Coaches");
            Console.WriteLine("3. Update Coach Team");
            Console.WriteLine("4. Delete Coach");
            Console.WriteLine("5. Search Coach");
            Console.WriteLine("0. Back to Main Menu");
            Console.Write("Enter your choice: ");

            try
            {
                choice = int.Parse(Console.ReadLine());

                if (choice == 1) AddCoach();
                else if (choice == 2) ViewAllCoaches();
                else if (choice == 3) UpdateCoachTeam();
                else if (choice == 4) DeleteCoach();
                else if (choice == 5) SearchCoach();
                else if (choice == 0) Console.WriteLine("Returning to main menu...");
                else Console.WriteLine("Option not implemented.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static void AddCoach()
    {
        Console.Write("Enter Coach Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Coach Age: ");
        int age = int.Parse(Console.ReadLine());

        if (age < 0)
            throw new InvalidAgeException($"Age {age} is not valid. Age cannot be negative.");

        Console.Write("Enter Coach Team: ");
        string team = Console.ReadLine();

        Console.Write("Enter Coach Experience (years): ");
        int exp = int.Parse(Console.ReadLine());

        Coach c = new Coach(name, age, team, exp);
        coaches.Add(c);

        Console.WriteLine("Coach added successfully!");
    }

    static void ViewAllCoaches()
    {
        if (coaches.Count == 0)
        {
            Console.WriteLine("No coaches found.");
            return;
        }

        Console.WriteLine("\n--- All Coaches ---");
        int index = 1;
        foreach (Coach coach in coaches)
        {
            Console.Write($"{index}. ");
            coach.ShowInfo();
            index++;
        }
    }

    static void UpdateCoachTeam()
    {
        ViewAllCoaches();
        if (coaches.Count == 0) return;

        Console.Write("Enter Coach Number to Update Team: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= coaches.Count)
        {
            Console.WriteLine("Invalid coach number.");
            return;
        }

        Console.Write("Enter new team: ");
        string newTeam = Console.ReadLine();

        coaches[index].Team = newTeam;
        Console.WriteLine("Coach team updated successfully!");
    }

    static void DeleteCoach()
    {
        ViewAllCoaches();
        if (coaches.Count == 0) return;

        Console.Write("Enter Coach Number to Delete: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= coaches.Count)
        {
            Console.WriteLine("Invalid coach number.");
            return;
        }

        Console.WriteLine($"Deleted: {coaches[index].Name}");
        coaches.RemoveAt(index);
    }

    static void SearchCoach()
    {
        Console.Write("Enter Coach Name to Search: ");
        string keyword = Console.ReadLine().ToLower();

        bool found = false;
        foreach (Coach coach in coaches)
        {
            if (coach.Name.ToLower().Contains(keyword))
            {
                coach.ShowInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No coaches found with that name.");
        }
    }

    static void MatchMenu()
    {
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n--- MATCH MANAGEMENT ---");
            Console.WriteLine("1. Add Match");
            Console.WriteLine("2. View All Matches");
            Console.WriteLine("3. Update Match Score");
            Console.WriteLine("4. Update Match Venue");
            Console.WriteLine("5. Delete Match");
            Console.WriteLine("6. Search Match");
            Console.WriteLine("0. Back to Main Menu");
            Console.Write("Enter your choice: ");

            try
            {
                choice = int.Parse(Console.ReadLine());

                if (choice == 1) AddMatch();
                else if (choice == 2) ViewAllMatches();
                else if (choice == 3) UpdateMatchScore();
                else if (choice == 4) UpdateMatchVenue();
                else if (choice == 5) DeleteMatch();
                else if (choice == 6) SearchMatch();
                else if (choice == 0) Console.WriteLine("Returning to main menu...");
                else Console.WriteLine("Option not implemented.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static void AddMatch()
    {
        Console.Write("Enter Home Team: ");
        string home = Console.ReadLine();

        Console.Write("Enter Away Team: ");
        string away = Console.ReadLine();

        Console.Write("Enter Match Date (YYYY-MM-DD): ");
        string date = Console.ReadLine();

        Console.Write("Enter Match Venue: ");
        string venue = Console.ReadLine();

        Match m = new Match(home, away, date, venue);
        matches.Add(m);

        Console.WriteLine("Match added successfully!");
    }

    static void ViewAllMatches()
    {
        if (matches.Count == 0)
        {
            Console.WriteLine("No matches found.");
            return;
        }

        Console.WriteLine("\n--- All Matches ---");
        int index = 1;
        foreach (Match match in matches)
        {
            Console.Write($"{index}. ");
            match.ShowInfo();
            index++;
        }
    }

    static void UpdateMatchScore()
    {
        ViewAllMatches();
        if (matches.Count == 0) return;

        Console.Write("Enter Match Number to Update Score: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= matches.Count)
        {
            Console.WriteLine("Invalid match number.");
            return;
        }

        Console.Write("Enter Home Team Score: ");
        int homeScore = int.Parse(Console.ReadLine());

        if (homeScore < 0)
            throw new InvalidScoreException($"Score {homeScore} is not valid. Score cannot be negative.");

        Console.Write("Enter Away Team Score: ");
        int awayScore = int.Parse(Console.ReadLine());

        if (awayScore < 0)
            throw new InvalidScoreException($"Score {awayScore} is not valid. Score cannot be negative.");

        matches[index].HomeScore = homeScore;
        matches[index].AwayScore = awayScore;
        matches[index].IsCompleted = true;

        Console.WriteLine("Match score updated successfully!");
    }

    static void UpdateMatchVenue()
    {
        ViewAllMatches();
        if (matches.Count == 0) return;

        Console.Write("Enter Match Number to Update Venue: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= matches.Count)
        {
            Console.WriteLine("Invalid match number.");
            return;
        }

        Console.Write("Enter new venue: ");
        string venue = Console.ReadLine();
        matches[index].Venue = venue;

        Console.WriteLine("Match venue updated successfully!");
    }

    static void DeleteMatch()
    {
        ViewAllMatches();
        if (matches.Count == 0) return;

        Console.Write("Enter Match Number to Delete: ");
        int number = int.Parse(Console.ReadLine());
        int index = number - 1;

        if (index < 0 || index >= matches.Count)
        {
            Console.WriteLine("Invalid match number.");
            return;
        }

        Console.WriteLine($"Deleted: {matches[index].HomeTeam} vs {matches[index].AwayTeam}");
        matches.RemoveAt(index);
    }

    static void SearchMatch()
    {
        Console.Write("Enter Team Name to Search in Matches: ");
        string keyword = Console.ReadLine().ToLower();

        bool found = false;
        foreach (Match match in matches)
        {
            if (match.HomeTeam.ToLower().Contains(keyword) || match.AwayTeam.ToLower().Contains(keyword))
            {
                match.ShowInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No matches found with that team.");
        }
    }

    static void ShowStandings()
    {
        if (matches.Count == 0)
        {
            Console.WriteLine("No matches found.");
            return;
        }

        List<string> teams = new List<string>();
        foreach (Match match in matches)
        {
            if (!teams.Contains(match.HomeTeam, StringComparer.OrdinalIgnoreCase))
                teams.Add(match.HomeTeam);
            if (!teams.Contains(match.AwayTeam, StringComparer.OrdinalIgnoreCase))
                teams.Add(match.AwayTeam);
        }

        Console.WriteLine("\n--- LEAGUE STANDINGS ---");
        Console.WriteLine($"{"Team",-20} {"Played",6} {"Won",6} {"Drawn",6} {"Lost",6} {"Points",6}");
        Console.WriteLine(new string('-', 60));

        foreach (string team in teams)
        {
            int played = 0, won = 0, drawn = 0, lost = 0, points = 0;

            foreach (Match match in matches)
            {
                bool isHomeTeam = match.HomeTeam.Equals(team, StringComparison.OrdinalIgnoreCase);
                bool isAwayTeam = match.AwayTeam.Equals(team, StringComparison.OrdinalIgnoreCase);

                if (isHomeTeam || isAwayTeam)
                {
                    played++;
                    if (match.IsCompleted)
                    {
                        if ((isHomeTeam && match.HomeScore > match.AwayScore) ||
                            (isAwayTeam && match.AwayScore > match.HomeScore))
                        {
                            won++;
                            points += 3;
                        }
                        else if (match.HomeScore == match.AwayScore)
                        {
                            drawn++;
                            points += 1;
                        }
                        else
                        {
                            lost++;
                        }
                    }
                }
            }

            Console.WriteLine($"{team,-20} {played,6} {won,6} {drawn,6} {lost,6} {points,6}");
        }
    }
}
