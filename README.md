The project follows a structured workflow to record and monitor improvement activities:

First, a user logs into the system and enters details of an improvement activity (description, department, date, benefits, etc.). This data is sent to the backend through REST APIs and stored in the database.

Next, an approver reviews the submitted activity. They verify the details and either approve it or request changes. Only approved records move forward.

Once approved, the activity is stored for tracking and monitoring. Users can view and update progress when needed.

An admin (master role) oversees the entire system—managing users, monitoring all activities across departments, and generating reports.

Behind the scenes, the backend handles all operations like storing, retrieving, and updating data using APIs and database integration. This ensures smooth, organized, and efficient tracking of improvement activities.
