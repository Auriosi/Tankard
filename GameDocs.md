# Introduction
This document provides an explanation of how every system in Tavern Keeper works from a mod developer's perspective.

**NOTICE: Because Tavern Keeper is still in Early Access, this document is subject to change as the game evolves.**

## Internationalization (i18n)
### Gh.Tk.I18n
The core of the internationalization system seems to be based around the Gh.Tk.I18n class, which provides methods and fields for managing localized strings.
#### Methods
| Name | Description | Parameters | Returns |
|------|-------------|------------|---------|
| private static AddEntry | Adds a new localization entry to the main database. | Gh.Tk.I18nMainDbEntry mainDbEntry | void |
| public static AddEntryFor | Adds a new localization entry for the provided string. | string original, string comments, bool ignoreForTranslation, string translationType, string context, string translationComment = null, string contentOverrideForHash = null | void |
| public static GetContent | Retrieves the localized content for the given content hash. | string contentHash, bool useFallbackLanguage = false, bool returnNullIfNotFound = false, bool useAudioLanguage = false | string |
| public static GetHash | Computes the hash for the given string. | string text | string |
| public static GetHashWithFallback | Computes the hash for the given string, using the fallback language if necessary. | string text | string |
| public static GetOSLanguage | Retrieves an ISO language code based on the operating system's language settings. | None | string |
| public static Init | Unknown behavior. | string language = "en" | void |
| public static InitCore | Unknown behavior. | string language = "en" | void |
| private static OnToggleEnglish | Unknown behavior. | UnityEngine.InputSystem.InputAction.CallbackContext obj | void |
| public static ShowLanguageWarning | Unknown behavior. | System.Action callback = null | void |
| private static SwitchToNextLanguage | Unknown behavior. | UnityEngine.InputSystem.InputAction.CallbackContext obj | void |
| public static TrimText | Unkonwn behavior. | string value | string |
| private static bool TryLoadLanguageDb | Unknown behavior. | string language | bool |

#### Properties
| Name | Description | Type |
|------|-------------|------|
| public static CurrentAudioLanguage | The ISO code of the current audio language. | string |
| public static CurrentLanguage | The ISO code of the current text language. | string |
| public static CurrentLanguageCulture | The culture info object for the current language. | System.Globalization.CultureInfo |
| private static LanguageDicts | A dictionary mapping language codes to their respective key-text dictionaries. | System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, Gh.Tk.I18nLanguageEntry>> |

#### Fields
| Name | Description | Type |
|------|-------------|------|
| public static AfterLanguageChanged | An event triggered after the language has been changed. | EventHandler<Gh.ValueChangedEventArgs\<string>> |
| public static BeforeLanguageChanged | An event triggered before the language is changed. | EventHandler<Gh.ValueChangedEventArgs\<string>> |
| private static CurrentAudioLanguageDict | The dictionary for the current audio language. | System.Collections.Generic.Dictionary<string, Gh.Tk.I18nLanguageEntry> |
| private static CurrentLanguageDict | The dictionary for the current text language. | System.Collections.Generic.Dictionary<string, Gh.Tk.I18nLanguageEntry> |
| public static FallbackLanguageDict | The dictionary for the fallback language. | System.Collections.Generic.Dictionary<string, Gh.Tk.I18nLanguageEntry> |
| public static GameName | The key for the game's name. | string |
| public static I18nFolder | Unknown behavior. | string |
| public static NextGlobalOrder | Unknown behavior. | int |
| public static OnLanguageChanged | An event triggered when the language has changed. | EventHandler |
| private static _currentAudioLanguage | The ISO code of the current audio language. | string |
| private static _currentLanguage | The ISO code of the current text language. | string |
| private static _currentLanguageCulture | The culture info object for the current language. | System.Globalization.CultureInfo |
| private static _mainDatabase | The main localization database. | System.Collections.Generic.Dictionary<string, Gh.Tk.I18nMainDbEntry> |
| private static _shouldUpdateGlobalOrder | Unknown behavior. | bool |
| private static _toggleLanguage | Unknown behavior. | string |
| private static _trimTextSb | Unknown behavior. | System.Text.StringBuilder |

#### Constants
| Name | Description | Type | Value |
|------|-------------|------|-------|
| public CustomI18nFolder | Unknown behavior. | string | "CustomI18n" |
| public TranslationsFolder | Unknown behavior. | string | "translations" |

## UI
