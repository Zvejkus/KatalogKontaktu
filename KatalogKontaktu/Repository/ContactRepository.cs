using System.Runtime;
using KatalogKontaktu.Models;
using Microsoft.Data.Sqlite;

namespace KatalogKontaktu.Repository
{
    public class ContactRepository
    {
        private readonly string _connectionString;

        public ContactRepository(DbSettings settings)
        {
            _connectionString = settings.ConnectionString;
        }

        // Volá se při startu aplikace
        /// <summary>
        /// Kontroluje, zda existuje databáze a tabulka
        /// </summary>
        /// <returns></returns>
        public async Task EnsureDatabaseAsync()
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
        CREATE TABLE IF NOT EXISTS Contacts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FirstName TEXT NOT NULL,
            LastName TEXT NOT NULL,
            Email TEXT,
            Phone TEXT
        );
        """;

            await cmd.ExecuteNonQueryAsync();
        }

        /// <summary>
        /// Načítání všech kontaktů pro použití v Radzen datagridu
        /// </summary>
        /// <param name="skip">Kolik záznamů se má přeskočit</param>
        /// <param name="top">Začátek stránek</param>
        /// <param name="orderBy">Parametr pro třídění záznamů</param>
        /// <param name="filter">Parametr pro filtrování záznamů</param>
        /// <returns></returns>
        public async Task<(List<Contact> Data, int Count)> LoadAsync(
            int skip,
            int top)
        {
            var data = new List<Contact>();

            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // základ dotazu
            var sql = "FROM Contacts WHERE 1=1 ";

            var countCmd = connection.CreateCommand();
            countCmd.CommandText = $"SELECT COUNT(*) {sql}";
            var count = (long)await countCmd.ExecuteScalarAsync();

            var dataCmd = connection.CreateCommand();
            dataCmd.CommandText =
                $"""
                SELECT *
                {sql}
                LIMIT $top OFFSET $skip
                """;

            dataCmd.Parameters.AddWithValue("$top", top);
            dataCmd.Parameters.AddWithValue("$skip", skip);

            await using var reader = await dataCmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                data.Add(new Contact
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }

            return (data, (int)count);
        }

        /// <summary>
        /// Přidání nového kontaktu do DB
        /// </summary>
        /// <param name="contact">Kompletní info kontaktu k přidání</param>
        /// <returns></returns>
        public async Task<int> AddAsync(Contact contact)
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText =
                """
                INSERT INTO Contacts (FirstName, LastName, Email, Phone)
                VALUES ($fn, $ln, $em, $ph);
                SELECT last_insert_rowid();
                """;

            cmd.Parameters.AddWithValue("$fn", contact.FirstName);
            cmd.Parameters.AddWithValue("$ln", contact.LastName);
            cmd.Parameters.AddWithValue("$em", contact.Email);
            cmd.Parameters.AddWithValue("$ph", contact.Phone);

            var id = (long)await cmd.ExecuteScalarAsync();
            return (int)id;
        }

        /// <summary>
        /// Smazání konkrétního kontaktu ze seznamu/DB
        /// </summary>
        /// <param name="id">Id konkrétního kontaktu</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(int id)
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Contacts WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);

            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }

        /// <summary>
        /// Editace konkrétního záznamu v DB
        /// </summary>
        /// <param name="contact">Vstupem je existující kontakt</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(Contact contact)
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText =
                """
                UPDATE Contacts
                SET FirstName = $fn,
                    LastName  = $ln,
                    Email     = $em,
                    Phone     = $ph
                WHERE Id = $id
                """;

            cmd.Parameters.AddWithValue("$fn", contact.FirstName);
            cmd.Parameters.AddWithValue("$ln", contact.LastName);
            cmd.Parameters.AddWithValue("$em", contact.Email);
            cmd.Parameters.AddWithValue("$ph", contact.Phone);
            cmd.Parameters.AddWithValue("$id", contact.Id);

            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }

        /// <summary>
        /// Načtení všech dat pro GET endpoint ve WebAPI
        /// </summary>
        /// <returns>Vrací seznam kontaktů</returns>
        public async Task<List<Contact>> GetAllAsync()
        {
            var data = new List<Contact>();

            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Contacts ORDER BY LastName, FirstName";

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                data.Add(new Contact
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }

            return data;
        }


    }
}
