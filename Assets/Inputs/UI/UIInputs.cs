// GENERATED AUTOMATICALLY FROM 'Assets/Inputs/UI/UIInputs.inputactions'

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class @UIInputs : IInputActionCollection, IDisposable
{
    public InputActionAsset asset { get; }
    public @UIInputs()
    {
        asset = InputActionAsset.FromJson(@"{
    ""name"": ""UIInputs"",
    ""maps"": [
        {
            ""name"": ""GlobalMenu"",
            ""id"": ""de6593c5-cfd2-43e6-9267-57f5728aa5b9"",
            ""actions"": [
                {
                    ""name"": ""Navigate"",
                    ""type"": ""Button"",
                    ""id"": ""e747bafa-c0e5-49d6-8904-119888acb9c8"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """"
                },
                {
                    ""name"": ""Select"",
                    ""type"": ""Button"",
                    ""id"": ""ebcdb5d8-f262-4552-ba4a-cb7f20522b05"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """"
                },
                {
                    ""name"": ""Back"",
                    ""type"": ""Button"",
                    ""id"": ""42cce769-6b3d-457d-914d-4f648393e02c"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """"
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""451e9ef6-4d03-4ce5-b3a8-3ac00390a4f7"",
                    ""path"": ""<Gamepad>/leftStick"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Navigate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""6171ceb9-ebd2-4ddf-8cd6-75ab3c8f2ae7"",
                    ""path"": ""<Gamepad>/dpad"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Navigate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": ""Keyboard Arrows"",
                    ""id"": ""f27deb35-33a1-403c-b98a-4e82aab76f2b"",
                    ""path"": ""2DVector"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": """",
                    ""action"": ""Navigate"",
                    ""isComposite"": true,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": ""up"",
                    ""id"": ""d0455b3e-a49b-498e-87ab-728c397cee15"",
                    ""path"": ""<Keyboard>/upArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""Navigate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""down"",
                    ""id"": ""c860617b-6241-4259-a91c-53e44caca2c5"",
                    ""path"": ""<Keyboard>/downArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""Navigate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""left"",
                    ""id"": ""0e57a944-543b-4848-a8a4-60916156ff93"",
                    ""path"": ""<Keyboard>/leftArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""Navigate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""right"",
                    ""id"": ""9fd6a2f1-8cb8-4a79-b35c-4e4cf0bf1629"",
                    ""path"": ""<Keyboard>/rightArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""Navigate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": """",
                    ""id"": ""355c6ba9-c5de-4dd0-97bf-d83cfe7e4f39"",
                    ""path"": ""<Gamepad>/buttonEast"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Select"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""c4fbb792-7be6-4a5c-ac35-e030bd08bf73"",
                    ""path"": ""<Keyboard>/enter"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""Select"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""44969468-6542-4acc-9475-0b2df6335209"",
                    ""path"": ""<Gamepad>/buttonSouth"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Back"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""3af1ede1-40c8-4c92-93de-3f2166b8f221"",
                    ""path"": ""<Keyboard>/backspace"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""Back"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""BattleMenu"",
            ""id"": ""d73a3ad9-d1ee-43f7-af41-8aa257c94e90"",
            ""actions"": [
                {
                    ""name"": ""New action"",
                    ""type"": ""Button"",
                    ""id"": ""a1d872de-8e81-4e56-964f-2a531e2ca570"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """"
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""45f9d0fa-f64b-4458-9a81-926052c18fe4"",
                    ""path"": """",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": """",
                    ""action"": ""New action"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""OverworldMenu"",
            ""id"": ""7d0c2089-6a0c-4aa7-bd24-ad2f0ff885a4"",
            ""actions"": [
                {
                    ""name"": ""OpenPauseMenu"",
                    ""type"": ""Button"",
                    ""id"": ""283f066d-d332-4590-8ab4-f0572f13dbac"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """"
                },
                {
                    ""name"": ""OpenInGame"",
                    ""type"": ""Button"",
                    ""id"": ""e5866003-ef75-4159-844e-9c608248a7a5"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """"
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""bf0e5def-6029-455f-8f95-c28c66121fdb"",
                    ""path"": ""<Gamepad>/select"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""OpenInGame"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""35f55139-e80b-4f41-ad5e-29a24a97c8e8"",
                    ""path"": ""<Keyboard>/space"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""OpenInGame"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""a65e3006-a577-4d05-8321-16ac6e66a45f"",
                    ""path"": ""<Keyboard>/escape"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Keyboard"",
                    ""action"": ""OpenPauseMenu"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""25f6b446-08da-44bb-9554-9f4e62324696"",
                    ""path"": ""<Gamepad>/start"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""OpenPauseMenu"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        }
    ],
    ""controlSchemes"": [
        {
            ""name"": ""Gamepad"",
            ""bindingGroup"": ""Gamepad"",
            ""devices"": [
                {
                    ""devicePath"": ""<Gamepad>"",
                    ""isOptional"": false,
                    ""isOR"": false
                }
            ]
        },
        {
            ""name"": ""Keyboard"",
            ""bindingGroup"": ""Keyboard"",
            ""devices"": [
                {
                    ""devicePath"": ""<Keyboard>"",
                    ""isOptional"": false,
                    ""isOR"": false
                }
            ]
        }
    ]
}");
        // GlobalMenu
        m_GlobalMenu = asset.FindActionMap("GlobalMenu", throwIfNotFound: true);
        m_GlobalMenu_Navigate = m_GlobalMenu.FindAction("Navigate", throwIfNotFound: true);
        m_GlobalMenu_Select = m_GlobalMenu.FindAction("Select", throwIfNotFound: true);
        m_GlobalMenu_Back = m_GlobalMenu.FindAction("Back", throwIfNotFound: true);
        // BattleMenu
        m_BattleMenu = asset.FindActionMap("BattleMenu", throwIfNotFound: true);
        m_BattleMenu_Newaction = m_BattleMenu.FindAction("New action", throwIfNotFound: true);
        // OverworldMenu
        m_OverworldMenu = asset.FindActionMap("OverworldMenu", throwIfNotFound: true);
        m_OverworldMenu_OpenPauseMenu = m_OverworldMenu.FindAction("OpenPauseMenu", throwIfNotFound: true);
        m_OverworldMenu_OpenInGame = m_OverworldMenu.FindAction("OpenInGame", throwIfNotFound: true);
    }

    public void Dispose()
    {
        UnityEngine.Object.Destroy(asset);
    }

    public InputBinding? bindingMask
    {
        get => asset.bindingMask;
        set => asset.bindingMask = value;
    }

    public ReadOnlyArray<InputDevice>? devices
    {
        get => asset.devices;
        set => asset.devices = value;
    }

    public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

    public bool Contains(InputAction action)
    {
        return asset.Contains(action);
    }

    public IEnumerator<InputAction> GetEnumerator()
    {
        return asset.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Enable()
    {
        asset.Enable();
    }

    public void Disable()
    {
        asset.Disable();
    }

    // GlobalMenu
    private readonly InputActionMap m_GlobalMenu;
    private IGlobalMenuActions m_GlobalMenuActionsCallbackInterface;
    private readonly InputAction m_GlobalMenu_Navigate;
    private readonly InputAction m_GlobalMenu_Select;
    private readonly InputAction m_GlobalMenu_Back;
    public struct GlobalMenuActions
    {
        private @UIInputs m_Wrapper;
        public GlobalMenuActions(@UIInputs wrapper) { m_Wrapper = wrapper; }
        public InputAction @Navigate => m_Wrapper.m_GlobalMenu_Navigate;
        public InputAction @Select => m_Wrapper.m_GlobalMenu_Select;
        public InputAction @Back => m_Wrapper.m_GlobalMenu_Back;
        public InputActionMap Get() { return m_Wrapper.m_GlobalMenu; }
        public void Enable() { Get().Enable(); }
        public void Disable() { Get().Disable(); }
        public bool enabled => Get().enabled;
        public static implicit operator InputActionMap(GlobalMenuActions set) { return set.Get(); }
        public void SetCallbacks(IGlobalMenuActions instance)
        {
            if (m_Wrapper.m_GlobalMenuActionsCallbackInterface != null)
            {
                @Navigate.started -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnNavigate;
                @Navigate.performed -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnNavigate;
                @Navigate.canceled -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnNavigate;
                @Select.started -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnSelect;
                @Select.performed -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnSelect;
                @Select.canceled -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnSelect;
                @Back.started -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnBack;
                @Back.performed -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnBack;
                @Back.canceled -= m_Wrapper.m_GlobalMenuActionsCallbackInterface.OnBack;
            }
            m_Wrapper.m_GlobalMenuActionsCallbackInterface = instance;
            if (instance != null)
            {
                @Navigate.started += instance.OnNavigate;
                @Navigate.performed += instance.OnNavigate;
                @Navigate.canceled += instance.OnNavigate;
                @Select.started += instance.OnSelect;
                @Select.performed += instance.OnSelect;
                @Select.canceled += instance.OnSelect;
                @Back.started += instance.OnBack;
                @Back.performed += instance.OnBack;
                @Back.canceled += instance.OnBack;
            }
        }
    }
    public GlobalMenuActions @GlobalMenu => new GlobalMenuActions(this);

    // BattleMenu
    private readonly InputActionMap m_BattleMenu;
    private IBattleMenuActions m_BattleMenuActionsCallbackInterface;
    private readonly InputAction m_BattleMenu_Newaction;
    public struct BattleMenuActions
    {
        private @UIInputs m_Wrapper;
        public BattleMenuActions(@UIInputs wrapper) { m_Wrapper = wrapper; }
        public InputAction @Newaction => m_Wrapper.m_BattleMenu_Newaction;
        public InputActionMap Get() { return m_Wrapper.m_BattleMenu; }
        public void Enable() { Get().Enable(); }
        public void Disable() { Get().Disable(); }
        public bool enabled => Get().enabled;
        public static implicit operator InputActionMap(BattleMenuActions set) { return set.Get(); }
        public void SetCallbacks(IBattleMenuActions instance)
        {
            if (m_Wrapper.m_BattleMenuActionsCallbackInterface != null)
            {
                @Newaction.started -= m_Wrapper.m_BattleMenuActionsCallbackInterface.OnNewaction;
                @Newaction.performed -= m_Wrapper.m_BattleMenuActionsCallbackInterface.OnNewaction;
                @Newaction.canceled -= m_Wrapper.m_BattleMenuActionsCallbackInterface.OnNewaction;
            }
            m_Wrapper.m_BattleMenuActionsCallbackInterface = instance;
            if (instance != null)
            {
                @Newaction.started += instance.OnNewaction;
                @Newaction.performed += instance.OnNewaction;
                @Newaction.canceled += instance.OnNewaction;
            }
        }
    }
    public BattleMenuActions @BattleMenu => new BattleMenuActions(this);

    // OverworldMenu
    private readonly InputActionMap m_OverworldMenu;
    private IOverworldMenuActions m_OverworldMenuActionsCallbackInterface;
    private readonly InputAction m_OverworldMenu_OpenPauseMenu;
    private readonly InputAction m_OverworldMenu_OpenInGame;
    public struct OverworldMenuActions
    {
        private @UIInputs m_Wrapper;
        public OverworldMenuActions(@UIInputs wrapper) { m_Wrapper = wrapper; }
        public InputAction @OpenPauseMenu => m_Wrapper.m_OverworldMenu_OpenPauseMenu;
        public InputAction @OpenInGame => m_Wrapper.m_OverworldMenu_OpenInGame;
        public InputActionMap Get() { return m_Wrapper.m_OverworldMenu; }
        public void Enable() { Get().Enable(); }
        public void Disable() { Get().Disable(); }
        public bool enabled => Get().enabled;
        public static implicit operator InputActionMap(OverworldMenuActions set) { return set.Get(); }
        public void SetCallbacks(IOverworldMenuActions instance)
        {
            if (m_Wrapper.m_OverworldMenuActionsCallbackInterface != null)
            {
                @OpenPauseMenu.started -= m_Wrapper.m_OverworldMenuActionsCallbackInterface.OnOpenPauseMenu;
                @OpenPauseMenu.performed -= m_Wrapper.m_OverworldMenuActionsCallbackInterface.OnOpenPauseMenu;
                @OpenPauseMenu.canceled -= m_Wrapper.m_OverworldMenuActionsCallbackInterface.OnOpenPauseMenu;
                @OpenInGame.started -= m_Wrapper.m_OverworldMenuActionsCallbackInterface.OnOpenInGame;
                @OpenInGame.performed -= m_Wrapper.m_OverworldMenuActionsCallbackInterface.OnOpenInGame;
                @OpenInGame.canceled -= m_Wrapper.m_OverworldMenuActionsCallbackInterface.OnOpenInGame;
            }
            m_Wrapper.m_OverworldMenuActionsCallbackInterface = instance;
            if (instance != null)
            {
                @OpenPauseMenu.started += instance.OnOpenPauseMenu;
                @OpenPauseMenu.performed += instance.OnOpenPauseMenu;
                @OpenPauseMenu.canceled += instance.OnOpenPauseMenu;
                @OpenInGame.started += instance.OnOpenInGame;
                @OpenInGame.performed += instance.OnOpenInGame;
                @OpenInGame.canceled += instance.OnOpenInGame;
            }
        }
    }
    public OverworldMenuActions @OverworldMenu => new OverworldMenuActions(this);
    private int m_GamepadSchemeIndex = -1;
    public InputControlScheme GamepadScheme
    {
        get
        {
            if (m_GamepadSchemeIndex == -1) m_GamepadSchemeIndex = asset.FindControlSchemeIndex("Gamepad");
            return asset.controlSchemes[m_GamepadSchemeIndex];
        }
    }
    private int m_KeyboardSchemeIndex = -1;
    public InputControlScheme KeyboardScheme
    {
        get
        {
            if (m_KeyboardSchemeIndex == -1) m_KeyboardSchemeIndex = asset.FindControlSchemeIndex("Keyboard");
            return asset.controlSchemes[m_KeyboardSchemeIndex];
        }
    }
    public interface IGlobalMenuActions
    {
        void OnNavigate(InputAction.CallbackContext context);
        void OnSelect(InputAction.CallbackContext context);
        void OnBack(InputAction.CallbackContext context);
    }
    public interface IBattleMenuActions
    {
        void OnNewaction(InputAction.CallbackContext context);
    }
    public interface IOverworldMenuActions
    {
        void OnOpenPauseMenu(InputAction.CallbackContext context);
        void OnOpenInGame(InputAction.CallbackContext context);
    }
}
