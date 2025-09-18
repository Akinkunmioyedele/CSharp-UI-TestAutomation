Feature: Category
  This feature file contains a set of regression tests for the categories functionalit

Scenario Outline:Category_02_Verify that a user can identify list of <category> products while logged in
    When a user click on login link
	And a user Fill-in Username field with darmolyn
	And a user Fill-in Password field with schoolbag
	And a user click the Login button
	When a user clicks the <category> category link
	Then a user verifies the product displayed are of only <category> category

  Examples:
    | category |
    | Phones   |
    | Laptops  |
    | Monitors |


Scenario Outline: Category_02_Verify that a user can identify list of <category> products while not logged in
	When a user clicks the <category> category link
	Then a user verifies the product displayed are of only <category> category

  Examples:
    | category |
    | Phones   |
    | Laptops  |
    | Monitors |


      #This is another way of writing the above tests


#Scenario: Category_01_Verify that a user can identify list of Phones products while logged in
#	When a user click on login link
#	And a user Fill-in Username field with darmolyn
#	And a user Fill-in Password field with schoolbag
#	And a user click the Login button
#	And a user click the Phones category link
#	Then a user verify the product displayed are of only Phones category
#
#Scenario: Category_02_Verify that a user can identify list of Phones products while not logged in
#	When a user click the Phones category link
#	Then a user verify the product displayed are of only Phones category
#
#Scenario: Category_03_Verify that a user can identify list of Laptops products while logged in
#	When a user click on login link
#	And a user Fill-in Username field with darmolyn
#	And a user Fill-in Password field with schoolbag
#	And a user click the Login button
#	And a user click the Laptops category link
#	Then a user verify the product displayed are of only Laptops category
#
#Scenario: Category_04_Verify that a user can identify list of Laptops products while not logged in
#	And a user click the Laptops category link
#	Then a user verify the product displayed are of only Laptops category
#
#Scenario: Category_05_Verify that a user can identify list pf Monitors products while logged in
#	When a user click on login link
#	And a user Fill-in Username field with darmolyn
#	And a user Fill-in Password field with schoolbag
#	And a user click the Login button
#	And a user click the Monitors category link
#	Then a user verify the product displayed are of only Monitors category
#
#Scenario: Category_06_Verify that a user can identify list of Monitors products while not logged in
#	When a user click the Monitors category link
#	Then a user verify the product displayed are of only Monitors category
# 
