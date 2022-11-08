Feature: GetDateTimeOfSystem
	Use the 'Get Date Time' feature to validate that the system has the expected date/time values

@SmokeTest @MachineSettingsPanel @GetDateTimeOfSystem
Scenario: Verify the Date/Time of the system
	Given the DateTime button having the description 'Button to show the date format/time of the current machine' exists
		And the DateTime button is pressed
	When the DateTime result text box is enabled and populated with text
	Then the DateTime result should contain the following strings 
		| ValueToVerify															|
		| Id                         : Pacific Standard Time					|
		| DisplayName                : (UTC-08:00) Pacific Time (US & Canada)	|
		| StandardName               : Pacific Standard Time					|
		| DaylightName               : Pacific Daylight Time					|
		| BaseUtcOffset              : -08:00:00								|
		| SupportsDaylightSavingTime : True										|