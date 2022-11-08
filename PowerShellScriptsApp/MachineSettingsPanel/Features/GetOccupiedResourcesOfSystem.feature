Feature: GetOccupiedResourcesOfSystem
	Use the 'Get Occupied Resources of the Syste' feature to validate that the result text box shows the expected values

@SmokeTest @MachineSettingsPanel @GetOccupiedResourcesOfSystem
Scenario: Verify the Occupied Resources of the system
	Given the occupied resources button having the description 'Button to get the occupied resources of the machine' exists
		And the occupied resources button is pressed
	When the occupied resources result text box is enabled and populated with text
	Then the occupied resources result should contain the following string 'CPU usage [0-9]{2}.[0-9]{2} % █ RAM usage: [0-9]{2}.[0-9]{2} %'