# Project Title: Faculty Information Management Portal

**Semester:** Summer 2025/2026
**Students:** Sama Mohammed Albalooshi (202101604), Zainab Abbas Isa (202207120), Maram Fares Mohammad (202200283)

### Table of Contents:
1. [Project Description](#project-description)
2. [Requirements](#requirements)
3. [Script Folders](#scripts)
4. [Conclusion](#conclusion)

<a id="project-description"></a>
### Project Description:
The goal of this project is to create a portal that the faculty of University of Bahrain can use to update personal information, as well as upload
teaching information every semester.
The final prototype contains profiles for:

**Faculty**:
1. Dashboard that displays courses taught, total publications, profile completion, and semester submission progress.
2. Profile information that can be edited or updated at any time.
3. Options to upload courses taught that semester, CILO assessments for every course, and research publications.

**Administrator**:
1. Dashboard that displays total faculty, number of submissions and drafts that semester, and incomplete profiles.
2. Faculty records with search and filter feature that allows the admin to look up specific faculty by name and filter by department and/or status
   (submitted, draft, approved) and approve if the submission is complete.
3. Report generation page to view faculty summaries, teaching load reports, and publication information reports based on department.
4. Reminders page to issue reminders when semester submissions have not been completed or profiles need to be updated.

**Dean**:
1. Dashboard that displays statistics such as number of faculty, submission rate, total publications, total courses, and completion rate by department.
2. Department summaries that display department statistics in an organized report.

The portal also uses local authentication to secure user profiles and enforce the use of a strong password.

<a id="requirements"></a>
### Requirements:
These are the different platforms used in the completion of the portal:
* **React:** Open source JavaScript library used for the front-end development.
* **ASP.NET:** Open source framework used for developing the back-end development and building a web API.
* **SQL Server (mssql):** Extension installed on VS Code to set up pre-written relational database.
* **VS Code:** Code editor to write the code and build the application.

<a id="scripts"></a>
### Script Folders: 
#### FIMP-Portal : Where all of the front-end code is placed.
↳ **src**<br>
&ensp;↳ **layout:** Contains standard dashboard layout, sidebar/topbar specification, and notification bell layout.<br>
&ensp;↳ **ui:** Contains UI specification for form fields, modal pop-ups, and status badge colors.<br>
&ensp;↳ **constants:** Contains university department names, upload document types, and reminder types.<br>
&ensp;↳ **contexts:** Contains contexts for seamlessly passing down data through React components.<br>
&ensp;↳ **pages**<br>
&emsp;↳ **admin:** Contains all of the admin profile pages.<br>
&emsp;↳ **auth:** Contains login page and unauthorized page the user is redirected to if he/she fails to log in.<br>
&emsp;↳ **dean:** Contains all of the dean profile pages.<br>
&emsp;↳ **faculty:** Contains all of the faculty profile pages.<br>
&ensp;↳ **routes:** Used to map specific URL paths to corresponding components.<br>
&ensp;↳ **services:** Used to isolate utility functions into separate JavaScript files for the portal's different functionalities.<br>
&ensp;↳ **styles:** Contains the stylesheet that specifies the portal's theme.<br>

#### FIMP-API : Where all of the back-end code is placed.
↳ **Controllers:** Contains all of the files that handle and process incoming HTTP requests for different portal components and features.<br>
↳ **Data:** Contains the database tables (entities) and a DbSeeder for supplying essential data for the database.<br>
↳ **DTOs:** Objects used to carry data between different processes.<br>
↳ **Helpers:** <br>
↳ **Migrations:** Shows all of the DB migrations we made (changes that required DB changes).<br>
↳ **Models:** C# scripts that defines the DB tables for API interactions.<br>
↳ **Services:** Defines format for report generation and token generation when logging in.<br>

<a id="conclusion"></a>
### Conclusion:
* Throughout the process of completing this process, we were able to utilize platforms we had never interacted with before (React, ASP.NET Core, etc.)
  which allowed us to learn as we worked. This also helped us advance in our software programming skills, as we learned the convenience and ease of using
  these platforms rather than scripting from the ground-up.
