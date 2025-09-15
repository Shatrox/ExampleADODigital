// See https://aka.ms/new-console-template for more information
using ExampleADO.Model;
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
 
        Jokes j = new Jokes();
        j.id = id.Value;
        j.Title = titre;
        j.Body = reader["Body"] == DBNull.Value ? "" : reader["Body"].ToString();
        Console.WriteLine(titre);
        Console.WriteLine(id);
        Console.WriteLine(j.Body);
    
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

// Insertion d'une joke

// Connexion
DbConnection oCon= new SqlConnection (connectionString);
// Ouvrir
try 
{ 

    oCon.Open ();

}
catch (SqlException sqlex)
{

    Console.WriteLine(sqlex.Message);


}

if (oCon.State == System.Data.ConnectionState.Open)
{
    
    
    string titre = "l'histoire du scout";
    string body = "Censure";
    Jokes nouvelle = new Jokes();
    nouvelle.Title = titre; 
    nouvelle.Body = body;
    // Commande 
    DbCommand InsertCommand = oCon.CreateCommand();
    
    // Requette
    string maRequete = @"INSERT INTO JOKES (Title, Body) Values (@titre, @body)";

    DbParameter param = new SqlParameter();
    param.ParameterName = "titre";
    param.Value = titre;
    DbParameter param2 = new SqlParameter();
    param2.ParameterName = "body";
    param2.Value = body;
    // Des INFOS a Inserer
    InsertCommand.CommandText = maRequete;
    InsertCommand.Parameters.Add(param);
    InsertCommand.Parameters.Add(param2);
    //Executer
    InsertCommand.ExecuteNonQuery();
    //Fermer
    try 
    { 
        oCon.Close();



    }
    catch 
    { 
    
        
    
    }


}