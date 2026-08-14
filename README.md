Fortnite Character Collection

Purpose
This is an app for keeping track of a collection of Fortnite characters. You can see all your characters, add, edit, and delete them. The project has three parts all inside one .NET solution: 
1.FortniteCharacterApi - Web API built with C#. This is the "backend" ; it stores the character data (in memory, not a database) and handles requests to view, add, edit, and delete characters. 
2.FortniteCharacterClient - console app. This is what the user actually runs and types into It talks to the Web API to get things done. 
3.FortniteCharacterTests - test project. It automatically checks that the API's code works the way it's supposed to.

How to Build and Run It: You'll need the .NET SDK installed on your computer. 
1. Build everything open a terminal in the main project folder (where FortniteCharacterCollection.slnx is) and run: 
dotnet build 
2. Start the Web API 
Open a terminal and run: 
cd FortniteCharacterApi 
dotnet run 
Leave this terminal open it needs to keep running in the background. It will show a web address like http://localhost:5198 
3. Start the Console App
Open a second separate terminal (keep the API one running) and run: 
cd FortniteCharacterClient 
dotnet run
A menu will show up. Use it to view, add, edit, or delete characters. 
4. Run the Test Open a terminal and run: 
cd FortniteCharacterTests 
dotnet test 
This runs all the automated tests and tells you if they pass or fail.

What I Learned From This Project/Course
Setting up the Web API was a little easier than I expected since I had done something similar once before, but I was still pretty new to it. Some of the debugging along the way wasn't too bad, but other bugs took a while to track down and fix. Writing the automated tests was a new experience for me and was a little frustrating at first, but I got through it and ended up with a working test suite. I came into this course with little to no programming experience. Over the course I went from not knowing much at all to being able to build a working app with a web API, a console app that talks to it and automated tests all connected to actually working.

What I Would Do Differently With More Time
If I had more time, I would connect the app to a real database instead of storing everything in memory, so the data would actually save between runs. I'd also add more fields to the character data and improve the error handling throughout the app.

Use of AI 
I used AI as a learning aid to explain the questions I asked when something didn't make sense. Help for explaining concepts as I ran into them, such as namespaces, dependency injection/singletons, async/await, and how httpclient sends requests to a Web API. Help with adding singleton to program.cs. Also to help make starter code for unittest.cs
