// See https://aka.ms/new-console-template for more information
using Microsoft.Data.SqlClient;
using System.Data.Common;

Console.WriteLine("Hello, World!");

//Me connecter a la DB
//Definir le chemin contant l'ip, les informations d'authentication
string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ExampleADO;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
    //Creer un objet permettant de se connecter
    SqlConnection connection = new SqlConnection (connectionString);
try 
{
    //Appeler la methode qui permettra de se connecter
    //Verifier qu'on est connecte

    connection.Open ();
    
}
catch(Exception ex)
{
    Console.WriteLine($"Erreur de connexion db: {ex.Message}");
}

if (connection.State == System.Data.ConnectionState.Open) 
{

    // Executer une requete select
    /* string sqlQuery = @"SELECT Id, Title, Body, FROM Jokes";
    DbCommand command = connection.CreateCommand();
    command.CommandText = sqlQuery;
    command.CommandType = System.Data.CommandType.StoredProcedure;
    command.Parameters.Add(new SqlParameter("motcle", "vache")); */



    string sqlQuery = @"SELECT Id, Title, Body FROM Jokes";
    DbCommand command = connection.CreateCommand ();
    command.CommandText = sqlQuery;
   
    // Afficher le resultat de ma requete 

    DbDataReader reader = command.ExecuteReader ();
    while (reader.Read()) 
    { 
        int? id = reader ["Id"]==DBNull.Value? null:(int?)reader["Id"];
        string? titre = reader["Title"]==DBNull.Value?"":reader["Title"].ToString();
        string? body = reader["Body"] == DBNull.Value ? "" : reader["Body"].ToString();
        Console.WriteLine(titre);
        Console.WriteLine(id);
        Console.WriteLine(body);
    
    }
}



//Je ferme

try
{
    connection.Close();
}
catch (Exception closeex)
{
    Console.WriteLine("Erreur de desconnexion db");
}