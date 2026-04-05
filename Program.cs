using Dapper;
using EFP48.DapperCore.Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace EFP48
{
	public class Program
	{


		public static void Main(string[] args)
		{
			// TODO: Відокремити логіку створення таблиць та данних в окремі методи
			string connectionString = @"
Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\vs 2026 projects\EFP48\db_dapper.mdf"";Integrated Security=True
";
			using IDbConnection connection = new SqlConnection(connectionString);

			string query = @"
DROP TABLE IF EXISTS Users;
CREATE TABLE Users
(
	Id UNIQUEIDENTIFIER PRIMARY KEY,
	Name NVARCHAR(255) NOT NULL,
	Surname NVARCHAR(255) NOT NULL,
	Age INT NOT NULL
);
";
			//connection.Execute(query);

			var users = new List<User>
			{
				new User{ Id = Guid.Parse("04bbde30-117c-4a22-94b4-0e41bd791107"), Name="Tom", Surname= "Due", Age= 20},
				new User{ Id = Guid.Parse("94afbd00-0ece-4c63-abe1-6ce931e9d9f2"), Name="Alex", Surname="Jackson", Age= 24},
				new User{ Id = Guid.Parse("d579c666-059e-481a-97fb-f1b0e7405978"), Name="Bill", Surname="White", Age= 21},
			};

			query = @"INSERT INTO Users(Id, Name, Surname, Age) VALUES(@Id, @Name, @Surname, @Age)";
			//connection.Execute(query, users);

			query = @"SELECT * FROM Users as u ORDER BY u.Age DESC";

			var q_users = connection.Query<User>(query).ToList();

			if (q_users != null)
			{
				foreach (var item in q_users)
				{
					Console.WriteLine(item);
				}
			}

			Guid searchId = Guid.Parse("04bbde30-117c-4a22-94b4-0e41bd791107");


			query = @"SELECT u.Name, u.Surname FROM Users as u WHERE u.Id = @Id";
			var user = connection.QueryFirstOrDefault<UserCard>(query, new { Id = searchId });



			if (user != null) Console.WriteLine(user);

			query = @"
DROP TABLE IF EXISTS Posts;
CREATE TABLE Posts
(
	Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	UserId UNIQUEIDENTIFIER NOT NULL,
	Title NVARCHAR(200) NOT NULL,
	Like_Ammount INT NOT NULL,
	CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
	DeletedAt DATETIME DEFAULT NULL,
	CONSTRAINT fk_post_user FOREIGN KEY (UserId) REFERENCES Users(Id)
);
";

			//connection.Execute(query);

			query = @"INSERT INTO Posts(UserId, Title, Like_Ammount) VALUES(@UserId, @Title, @Like_Ammount)";

			var list = new[]
			{
				new {UserId = Guid.Parse("04bbde30-117c-4a22-94b4-0e41bd791107"), Title= "Oh this a great day", Like_Ammount = 43},
				new {UserId = Guid.Parse("94afbd00-0ece-4c63-abe1-6ce931e9d9f2"), Title= "Hello world", Like_Ammount = 32}
			}.ToList();

			
			//connection.Execute(query, list);

			// використовуємо тільки якщо не використовуємо using. Connection це некерованний ресурс.
			//connection.Close();

			query = @"
SELECT u.Id, u.Name, u.Surname, u.Age,p.Title
FrOm Users u
JOIN Posts p ON u.Id = p.UserId;
";

			var result = connection.Query<User, Post, Post>(
				query,
				(user, post) =>
				{
					post.User = user;
					return post;
				}, splitOn: "Title");

			Console.WriteLine("Count: {0}", result.Count());

			foreach (var item in result)
			{
				Console.WriteLine(item.Title);
				Console.WriteLine(item.User);
			}

			query = @"
SELECT (u.Name+' '+u.Surname) as FullName, COUNT(p.Id) as PostCount 
FROM Users u
LEFT JOIN Posts p ON u.Id = p.UserId
GROUP BY u.Name, u.Surname
";

			var postCount_result = connection.Query<UserPostCount>(query).ToList();

			foreach (var item in postCount_result)
			{
				Console.WriteLine($"{item.FullName}-> posts: {item.PostCount}");
			}

			query = @"
DROP TABLE IF EXISTS Comments;
CREATE TABLE Comments
(
	Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	UserId UNIQUEIDENTIFIER NOT NULL,
	PostId UNIQUEIDENTIFIER NOT NULL,
	Comment_Text NVARCHAR(200) NOT NULL,
	Like_Ammount INT NOT NULL,
	CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
	DeletedAt DATETIME DEFAULT NULL,
	CONSTRAINT fk_comment_user FOREIGN KEY (UserId) REFERENCES Users(Id),
	CONSTRAINT fk_comment_post FOREIGN KEY (PostId) REFERENCES Posts(Id)
);
";
			//connection.Execute(query);

			query = @"INSERT INTO Posts(Id, UserId, Title, Like_Ammount) VALUES(@Id, @UserId, @Title, @Like_Ammount)";

			Post post = new Post { UserId = Guid.Parse("d579c666-059e-481a-97fb-f1b0e7405978"), Id = Guid.NewGuid(), Title = "The night is such beauty", Like_Ammount = 45};

			//connection.Execute(query, post);

			query = @"SELECT * FROM Posts ORDER BY CreatedAt";

			var posts = connection.Query<Post>(query).ToList();

			List<Comment> comments = new List<Comment>
			{
				new Comment { Id = Guid.NewGuid(), UserId = Guid.Parse("04bbde30-117c-4a22-94b4-0e41bd791107"), PostId = posts[2].Id, Comment_Text = "NO THE DAY IS MORE BEAUTIFUL!!!!!", Like_Ammount = 1},
				new Comment { Id = Guid.NewGuid(), UserId = Guid.Parse("d579c666-059e-481a-97fb-f1b0e7405978"), PostId = posts[1].Id, Comment_Text = "Hello to you too!", Like_Ammount = 21},
				new Comment { Id = Guid.NewGuid(), UserId = Guid.Parse("94afbd00-0ece-4c63-abe1-6ce931e9d9f2"), PostId = posts[0].Id, Comment_Text = "Liar. It was raining.", Like_Ammount = 3}
			};

			query = @"INSERT INTO Comments(Id, UserId, PostId, Comment_Text, Like_Ammount) VALUES(@Id, @UserId, @PostId, @Comment_Text, @Like_Ammount)";

			//connection.Execute(query, comments);

			List<string> text = new List<string>()
			{
				"You are right!", "Welcome and enjoy your stay.", "Yes it quite is.", "Nah it's cloudy", "Welcome, Welcome!", "NO IT IS NOT. IT'S TOO DARK."
			};

			Random r = new();

			List<Comment> more_comments = new List<Comment>();

			for (int i = 0; i < text.Count; i++)
			{
				more_comments.Add(new Comment { Id = Guid.NewGuid(), UserId = users[r.Next(users.Count)].Id, PostId = posts[i % 3].Id, Comment_Text = text[i], Like_Ammount = r.Next(1, 200) });
			}

			//connection.Execute(query, more_comments);

			query = @"
SELECT 
    P.Title as Post_Text,
    C.Comment_Text,
    C.Like_Ammount as Like_Ammount_Of_Comment
FROM Posts P
JOIN Comments C ON C.PostId = P.Id
WHERE C.Like_Ammount = (
    SELECT MAX(C2.Like_Ammount)
    FROM Comments C2
    WHERE C2.PostId = P.Id
)
AND C.DeletedAt IS NULL
AND P.DeletedAt IS NULL;";

			var post_comment_cards = connection.Query<PostCommentCard>(query).ToList();

			foreach(var item in post_comment_cards)
			{
                Console.WriteLine(item);
			}

			query = @"
SELECT
P.Title as Post_Title,
COUNT(C.Id) AS Comment_Count
FROM Posts P
JOIN Comments C ON P.Id = C.PostId
GROUP BY P.Title
";
			var comment_count = connection.Query<PostCommentCount>(query);

			foreach (var item in comment_count) {
                Console.WriteLine(@$"
-------------------------
Post Title: {item.Post_Title}
Comment_Count: {item.Comment_Count}
-------------------------");
			}

			query = @"
SELECT * FROM Users U
WHERE U.Id = (
SELECT TOP 1 C.UserId FROM Comments C
ORDER BY C.Like_Ammount DESC)";

			var popular_user = connection.QueryFirst<User>(query);

            Console.WriteLine(popular_user);

        }


		/*
		 1) В БД додайте до кожного користувача ще по декілька постів

		 2) В програмі, поверніть для кожного користувача самий останній пост
		 
		 */
	}

	class UserPostCount
	{
		public string FullName { get; set; }
		public int PostCount { get; set; }
	}

	class PostCommentCard
	{
		public string Post_Text { get; set; }
		public string Comment_Text { get; set; }
		public int Like_Ammount_Of_Comment { get; set; }

        public override string ToString()
        {
			return @$"
----------------------
Post_Text -> ""{Post_Text}""
Comment_Text -> ""{Comment_Text}""
Ammount of Likes in comment -> {Like_Ammount_Of_Comment}
----------------------
";
        }
    }

	class PostCommentCount
	{
		public string Post_Title { get; set; }
		public int Comment_Count { get; set; }
	}

	class UserCard
	{
		public string Name { get; set; }
		public string Surname { get; set; }
		public override string ToString()
		{
			return $@"
----------------------
Name -> {Name}
Surname -> {Surname}
----------------------
";
		}
	}
}
