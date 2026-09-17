using System;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jerbo.DevConsole {
    public static class Util {
        
        public struct CHAR {
            public const char SPACE = ' ';
            public const char NEW_LINE = '\n';
            public const char TAB = '\t';
            public const char SEPARATOR = ';';
        }
        
        public struct string_section {
            public int start_idx;
            public int length;
            public int end => start_idx + length;
            public bool found_start => length != 0;
        }
        
        public static int first_character_idx(ref string input) {
            int first_char = 0;
            for (int idx = 0; idx < input.Length; idx++) {
                if (input[idx] != CHAR.SPACE) {
                    first_char = idx;
                    break;
                }
            }

            return first_char;
        }

        public static void remove_spaces(ref string text) {
            if (text.Length <= 0) {
                return;
            }
            
            string_section[] sections = parse_string_for_remaining_sections(ref text, 0);
            int final_string_length = -1;
            for (int idx = 0; idx < sections.Length; idx++) {
                final_string_length += sections[idx].length;
            }

            if (text.Length == final_string_length) {
                return;
            }

            StringBuilder builder = new (final_string_length);
            for (int idx = 0; idx < sections.Length; idx++) {
                builder.Append(text[sections[idx].start_idx..sections[idx].end]);
            }

            text = builder.ToString();
        }
        
        public static string_section parse_string_for_section(ref string input_string, int start_idx) {
            string_section section = new (); 
		
            for (int idx = start_idx; idx < input_string.Length; idx++) {
                if (section.found_start == false && input_string[idx] != CHAR.SPACE) {
                    section.start_idx = idx;
                    section.length++;
                }
                else if (section.found_start) {
                    if (input_string[idx] == CHAR.SPACE) {
                        break;
                    }

                    section.length++;
                }
            }

            return section;
        }
        
        public static string_section[] parse_string_for_remaining_sections(ref string input_string, int start_idx) {

            int next_idx = start_idx;
            int section_count = count_sections_in_string(ref input_string, start_idx);
            string_section[] sections = new string_section[section_count];
	    
            for (int idx = 0; idx < section_count; idx++) {
                sections[idx] = parse_string_for_section(ref input_string, next_idx);
                next_idx = sections[idx].end;
            }

            return sections;
        }

        public static int count_sections_in_string(ref string input_string, int start_idx) {
            int count = 0;
            int next_idx = start_idx;

            while (next_idx < input_string.Length) {
                string_section section = new ();
			
                for (int idx = next_idx; idx < input_string.Length; idx++) {
                    if (section.found_start == false && input_string[idx] != CHAR.SPACE) {
                        section.start_idx = idx;
                        section.length++;
                    }
                    else if (section.found_start) {
                        if (input_string[idx] == CHAR.SPACE) {
                            break;
                        }
			
                        section.length++;
                    }
                }

                if (section.found_start) {
                    next_idx = section.end;
                    count++;
                }
                else {
                    break;
                }
            }

            return count;
        }
        
        public static bool inside(this Vector2 pos, Vector2 min, Vector2 max) {
            return pos.x >= min.x && pos.x <= max.x && pos.y >= min.y && pos.y <= max.y;
        }
        
        
#if UNITY_EDITOR
        public static T LoadFirstAsset<T>(params string[] search_folders) where T : Object {
            if (search_folders.Length <= 0) {
                search_folders = new[] { "Assets/" };
            }
            
            string[] asset_guids = UnityEditor.AssetDatabase.FindAssets( $"t:{typeof(T)}", search_folders);
            if (asset_guids == null || asset_guids.Length == 0) {
                Debug.LogError($"Could not find any assets of type {typeof(T)}!");
                return null;
            }
            
            string asset_path = UnityEditor.AssetDatabase.GUIDToAssetPath(asset_guids[0]);
            T asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(asset_path);
            if (asset == null) {
                Debug.LogError($"Loaded asset is null! Path: {asset_path}");
                return null;
            }
            
            return asset;
        }
        
        public static T[] load_all_assets_of_type<T>(params string[] search_folders) where T : Object {
            if (search_folders.Length <= 0) {
                search_folders = new[] { "Assets/" };
            }
            
            string[] asset_guids = UnityEditor.AssetDatabase.FindAssets( $"t:{typeof(T)}", search_folders );
            if (asset_guids == null || asset_guids.Length == 0) {
                Debug.LogError($"Could not find any assets of type {typeof(T)}!");
                return Array.Empty<T>();
            }

            T[] assets = new T[asset_guids.Length];
            for (int idx = 0; idx < asset_guids.Length; idx++) {
                string asset_path = UnityEditor.AssetDatabase.GUIDToAssetPath(asset_guids[idx]);
                assets[idx] = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(asset_path);
            }

            return assets;
        }
#endif
    }
}