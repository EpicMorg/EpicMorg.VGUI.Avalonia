Scheme
{
Colors
	{
	"BaseText"		"125 125 140 255"
	"BrightBaseText"	"145 145 160 255"
	"SelectedText"		"165 165 180 255"
	"DimBaseText"		"135 135 150 255"
	"LabelDimText"		"135 135 150 128"
	"ControlText"		"135 135 150 100"
	"BrightControlText"	"195 195 210 255"
	"DisabledText1"		"135 135 150 255"
	"DisabledText2"		"135 135 150 255"
	"DimListText"		"135 135 150 255"

	"ControlBG"		"0 0 0 255"
	"ControlDarkBG"		"45 45 55 255"
	"WindowBG"		"55 55 70 255"
	"SelectionBG"		"65 65 80 255"
	"SelectionBG2"		"100 100 125 255"
	"ListBG"		"45 45 55 255"

	"TitleText"		"195 195 210 255"
	"TitleDimText"		"150 150 165 255"
	"TitleBG"		"0 0 0 0"
	"TitleDimBG"		"0 0 0 0"
		
	"SliderTickColor"	"135 135 150 250"
	"SliderTrackColor"	"66 78 98 255"

	"BorderBright"		"65 65 80 255"
	"BorderDark"		"35 35 50 255"
	"BorderSelection"	"85 85 100 200"
	}


BaseSettings
	{
	"FgColor"		"ControlText"
	"BgColor"		"ControlBG"
	"LabelBgColor"		"ControlBG"
	"SubPanelBgColor"	"ControlBG"

	"DisabledFgColor1"	"DisabledText1"
	"DisabledFgColor2"	"DisabledText2"

	"TitleBarFgColor"		"TitleText"
	"TitleBarDisabledFgColor"	"TitleDimText"
	"TitleBarBgColor"		"TitleBG"
	"TitleBarDisabledBgColor"	"TitleDimBG"

	"TitleBarIcon"			"resource/icon_steam"
	"TitleBarDisabledIcon"		"resource/icon_steam_disabled"

	"TitleButtonFgColor"		"TitleText"
	"TitleButtonBgColor"		"ControlBG"
	"TitleButtonDisabledFgColor"	"TitleDimText"
	"TitleButtonDisabledBgColor"	"TitleDimBG"

	ComboBoxButton.BgColor			"WindowBG"
	ComboBoxButton.DisabledBgColor	"WindowBG"

	"TextCursorColor"	"BaseText"
	"URLTextColor"		"BrightBaseText"

		Menu
		{
		"FgColor"	    	"DimBaseText"
		"BgColor"	     	"ControlBG"
		"ArmedFgColor"		"BrightBaseText"
		"ArmedBgColor"		"SelectionBG"
		"DividerColor"		"BorderDark"

		"TextInset"		"6"
		}

		MenuButton
		{
		"ButtonArrowColor"	"DimBaseText"
		"ButtonBgColor"		"WindowBG"
     		"ArmedArrowColor"   	"BorderBright"
     		"ArmedBgColor"		"DimBaseText"
		}

		Slider
		{
		"SliderFgColor"		"ControlBG"
		"SliderBgColor"		"ControlDarkBG"
		}

		ScrollBarSlider
		{
		"BgColor"			"ControlBG"
		"ScrollBarSliderFgColor"	"ControlBG"
		"ScrollBarSliderBgColor"	"ControlDarkBG"
		"ButtonFgColor"			"DimBaseText"
		}


		"WindowFgColor"			"BaseText"
		"WindowBgColor"			"WindowBG"
		"WindowDisabledFgColor"		"DimBaseText"
		"WindowDisabledBgColor"		"ListBG"
		"SelectionFgColor"		"SelectedText"
		"SelectionBgColor"		"SelectionBG"
		"ListSelectionFgColor"		"SelectedText"
		"ListBgColor"			"ListBG"
		"BuddyListBgColor"		"ListBG"
		"ChatBgColor"			"WindowBG"
		"StatusSelectFgColor"		"BrightBaseText"
		"StatusSelectFgColor2"		"BrightControlText"
		"CheckButtonBorder1"   		"BorderDark"
		"CheckButtonBorder2"   		"BorderBright"
		"CheckButtonCheck"		"BrightControlText"
		"CheckBgColor"			"ListBG"

		BuddyButton
		{
		"FgColor1"		"ControlText"
		"FgColor2"		"DimListText"
		"ArmedFgColor1"		"BrightBaseText"
		"ArmedFgColor2"		"BrightBaseText"
		"ArmedBgColor"		"SelectionBG"
		}

		Chat
		{
		"TextColor"		"BrightControlText"
		"SelfTextColor"		"BaseText"
		"SeperatorTextColor"	"DimBaseText"
		}

		InGameDesktop
		{
		"MenuColor"			"200 200 200 255"
		"ArmedMenuColor"		"200 200 0 255"
		"DepressedMenuColor"		"0 0 0 0"
		"WidescreenBarColor"		"0 0 0 0"
		"MenuItemVisibilityRate"	"0.03"
		"MenuItemHeight"		"28"
		"GameMenuInset"			"32"
		}

		"SectionTextColor"	"BrightControlText"
		"SectionDividerColor"	"BorderDark"
	}

	Fonts
	{
	"Default"
		{
			"1"
			{
				"name"		"Tahoma"
				"tall"		"16"
				"weight"	"0"
			}
		}
		"DefaultUnderline"
		{
			"1"
			{
				"name"		"Tahoma"
				"tall"		"16"
				"weight"	"0"
				"underline" "1"
			}
		}
		"DefaultSmall"
		{
			"1"
			{
				"name"		"Tahoma"
				"tall"		"13"
				"weight"	"0"
			}
		}
		"DefaultVerySmall"
		{
			"1"
			{
				"name"		"Tahoma"
				"tall"		"12"
				"weight"	"0"
			}
		}
		"MenuLarge"
		{
			"1"
			{
				"name"		"Courier New"
				"tall"		"18"
				"weight"	"1000"
				"antialias" "0"
			}
		}
		"UiHeadline"
		{
			"1"
			{
				"name"		"Verdana"
				"tall"		"16"
				"weight"	"1000"
				"antialias" "0"
			}
		}


		"Marlett"
		{
			"1"
			{
				"name"		"Marlett"
				"tall"		"14"
				"weight"	"0"
				"symbol"	"1"
			}
		}
		
		"EngineFont"
		{
			"1"
			{
				"name"		"Verdana"
				"tall"		"12"
				"weight"	"600"
				"yres"	"480 599"
				"dropshadow"	"1"
			}
			"2"
			{
				"name"		"Verdana"
				"tall"		"13"
				"weight"	"600"
				"yres"	"600 767"
				"dropshadow"	"1"
			}
			"3"
			{
				"name"		"Verdana"
				"tall"		"14"
				"weight"	"600"
				"yres"	"768 1023"
				"dropshadow"	"1"
			}
			"4"
			{
				"name"		"Verdana"
				"tall"		"20"
				"weight"	"600"
				"yres"	"1024 1199"
				"dropshadow"	"1"
			}
			"5"
			{
				"name"		"Verdana"
				"tall"		"24"
				"weight"	"600"
				"yres"	"1200 6000"
				"dropshadow"	"1"
			}
		}	
		
		"CreditsFont"
		{
			"1"
			{
				"name"		"Trebuchet MS"
				"tall"		"18"
				"weight"	"600"
				"antialias"	"1"
			}
		}

		"Legacy_CreditsFont"
		{
			"1"
			{
				"name"		"Trebuchet MS"
				"tall"		"20"
				"weight"	"700"
				"antialias"	"1"
				"yres"	"1 10000"
			}
		}
	}



Borders
	{
	BaseBorder	"InsetBorder"
	ComboBoxBorder	"InsetBorder"
	BrowserBorder	"InsetBorder"
	ButtonBorder	"RaisedBorder"
	FrameBorder	"RaisedBorder"
	TabBorder	"RaisedBorder"
	MenuBorder	"RaisedBorder"

		InsetBorder
		{
			"inset" "0 0 1 1"
			Left
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}
		}

		RaisedBorder
		{
			"inset" "0 0 1 1"
			Left
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 1"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}
		}


		TitleButtonBorder
		{
			"inset" "0 0 1 1"
			Left
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "1 0"
				}
			}

			Top
			{
				"4"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}
		}

		TitleButtonDisabledBorder
		{
			"inset" "0 0 1 1"
			Left
			{
				"1"
				{
					"color" "BgColor"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BgColor"
					"offset" "1 0"
				}
			}
			Top
			{
				"1"
				{
					"color" "BgColor"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BgColor"
					"offset" "0 0"
				}
			}
		}

		TitleButtonDepressedBorder
		{
			"inset" "1 1 1 1"
			Left
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}
		}

		ScrollBarButtonBorder
		{
			"inset" "1 0 0 0"
			Left
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}
		}

		ScrollBarButtonDepressedBorder
		{
			"inset" "2 2 0 0"
			Left
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}
		}
		
		TabActiveBorder
		{
			"inset" "0 0 1 0"
			Left
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "ControlBG"
					"offset" "6 2"
				}
			}
		}


		ToolTipBorder
		{
			"inset" "0 0 1 0"
			Left
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}
		}


		ButtonKeyFocusBorder
		{
			"inset" "0 0 1 1"
			Left
			{
				"1"
				{
					"color" "BorderSelection"
					"offset" "0 0"
				}
				"2"
				{
					"color" "BorderBright"
					"offset" "0 1"
				}
			}
			Top
			{
				"1"
				{
					"color" "BorderSelection"
					"offset" "0 0"
				}
				"2"
				{
					"color" "BorderBright"
					"offset" "1 0"
				}
			}
			Right
			{
				"1"
				{
					"color" "BorderSelection"
					"offset" "0 0"
				}
				"2"
				{
					"color" "BorderDark"
					"offset" "1 0"
				}
			}
			Bottom
			{
				"1"
				{
					"color" "BorderSelection"
					"offset" "0 0"
				}
				"2"
				{
					"color" "BorderDark"
					"offset" "1 1"
				}
			}
		}

		ButtonDepressedBorder
		{
			"inset" "2 1 1 1"
			Left
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 1"
				}
			}

			Right
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "1 0"
				}
			}

			Top
			{
				"1"
				{
					"color" "BorderDark"
					"offset" "0 0"
				}
			}

			Bottom
			{
				"1"
				{
					"color" "BorderBright"
					"offset" "0 0"
				}
			}
		}
	}
}
