**EventHub - Campus Event Information Web App**
For Students (Viewers)
Event Discovery: Browse through "New" and "Ongoing" campus events.

Search & Filter: Quickly find events by title or category.

Real-time Updates: See the latest event details instantly.

RSVP System: Register for events with a single click.

Feedback & Ratings: Rate and review events to share your experience.

For Administrators
Comprehensive Dashboard: View key metrics (Total Events, RSVPs, Feedback).

Event Management: Create, Update, and Delete event listings.

Registration Control: Approve or manage student RSVPs.

Feedback Analysis: View user reviews grouped by event for better insights.

Role-Based Security: Secure access to the Admin Panel.

Tech Stack
Frontend: Blazor WebAssembly (.NET 8.0)

Database & Auth: Firebase Firestore & Firebase Authentication

Styling: Bootstrap 5 + Vanilla CSS

Icons: Bootstrap Icons

Setup Instructions
Prerequisites
.NET 8.0 SDK installed.

Visual Studio 2022 or VS Code.

A Firebase Project (Google Account required).

Steps to Run Locally
Clone the Repository:

Bash
git clone https://github.com/Rashmitha89/EventHub.git
cd EventHub
Configure Firebase:

Go to the Firebase Console.

Create a new project.

Register a "Web App" and copy the firebaseConfig object.

Open wwwroot/index.html and replace the existing firebaseConfig with your own.

Set Up Database Rules:

In Firestore, set up collections named events, rsvps, and feedback.

Ensure the security rules allow read/write access based on your requirements.

Run the Application:

Open the EventHub.sln solution in Visual Studio.

Press F5 or run:

Bash
dotnet run
The app will be available at http://localhost:5245.

Admin Credentials (Default for Testing)
Email: admin

Password: 1234 (Note: These are hardcoded for local testing in index.html)
