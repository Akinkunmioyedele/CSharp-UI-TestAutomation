Feature: Login

  As an Ecommerce user
  I want to be able to log in to my account
  So that I can access personalized features

Background: 
	Given that Demoblaze application is loaded
	When a user click on login link


  # Prerequisite: A user with "valid_user_001" and "valid_pass_001" MUST exist and be active.
Scenario: login_01_Verify that a user can login Successful
	When a user Fill-in Username field with darmolyn
	And a user Fill-in Password field with schoolbag
	And a user click the Login button
	Then a user must see a Welcome darmolyn message

    #This is another way of writing the above test
Scenario: login_02_TableFormat_Verify that user can login successfully
	When a user fill-in login detail form page with the data below
		| UserName | Password  |
		| darmolyn | schoolbag |
	And a user click the Login button
	Then a user must see a Welcome darmolyn message

  # Prerequisite: For the 'invalid_username' example, this user must NOT exist.
  # Prerequisite: For the 'valid_user_001' examples, this user must exist.
Scenario Outline: login_03_verify that users with invalid credentials can not login
	When a user fills-in a login form page with <UserName>, <Password>
	And a user click the Login button
	Then a user must see an error message containing <expected_error_message>
Examples:
	| UserName         | Password         | expected_error_message                 |
	|                  |                  | Please fill out Username and Password. |
	| darmolyn         |                  | Please fill out Username and Password. |
	|                  | schoolbag        | Please fill out Username and Password. |
	| invalid_username |                  | Please fill out Username and Password. |
	|                  | invalid_password | Please fill out Username and Password. |
	