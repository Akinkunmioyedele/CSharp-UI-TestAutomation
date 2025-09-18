Feature: Signup 
This feature file contains a set of regression tests for the sign-up functionality

Scenario Outline: SignUp_01_Verify user sign up page with various username and password combinations
	When a user click the signup link
	And a user enter <username> and <password>
	And a user click the Signup button
	Then a user must see an alert containing <outcome> of the signup process

Examples:

	| username | password   | outcome                                | Notes                                             |
	| newuser  | newpass124 | Sign up successful.                    | Test with new, valid details                      |
	| darmolyn | schoolbag  | This user already exist.               | Test with an existing user                        |
	| darmolyn | newpass100 | This user already exist.               | Test with an existing username and a new password |
	| newuser  | schoolbag  | Sign up successful.                    | Test with a new username and an existing password |
	|          |            | Please fill out Username and Password. | Test with blank username and password             |
	| userabc  |            | Please fill out Username and Password. | Test with blank password                          |
	|          | userpass   | Please fill out Username and Password. | Test with blank username                          |

