Feature: GetFreeSpaceOfSystem
	Use the 'Get Free Disk Resources of the System' feature to validate that the result text box shows the expected values

@SmokeTest @MachineSettingsPanel @GetFreeSpaceOfSystem
Scenario: Verify the Free Disk Resources of the system
	Given the button having the description 'Button to get the available disk space on the machine' exists
		And the free disk resources button is pressed
	When the free disk resources result text box is enabled and populated with text
	Then the free disk resources result should contain the following '<string>'
	
	Examples: 
	| string                                                                                         |
	| C: █ OCCUPIED SPACE - [0-9]{2}.[0-9]{3} \(in GBs\) █ FREE SPACE - [0-9]{2}.[0-9]{3} \(in GBs\) |
