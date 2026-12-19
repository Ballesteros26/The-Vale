using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem;

internal struct InputBindingResolver : IDisposable
{
	public int totalProcessorCount;

	public int totalCompositeCount;

	public int totalInteractionCount;

	public InputActionMap[] maps;

	public InputControl[] controls;

	public InputActionState.UnmanagedMemory memory;

	public IInputInteraction[] interactions;

	public InputProcessor[] processors;

	public InputBindingComposite[] composites;

	public InputBinding? bindingMask;

	private List<NameAndParameters> m_Parameters;

	public int totalMapCount => memory.mapCount;

	public int totalActionCount => memory.actionCount;

	public int totalBindingCount => memory.bindingCount;

	public int totalControlCount => memory.controlCount;

	public void Dispose()
	{
		memory.Dispose();
	}

	public void StartWithArraysFrom(InputActionState state)
	{
		maps = state.maps;
		interactions = state.interactions;
		processors = state.processors;
		composites = state.composites;
		controls = state.controls;
		if (maps != null)
		{
			Array.Clear(maps, 0, state.totalMapCount);
		}
		if (interactions != null)
		{
			Array.Clear(interactions, 0, state.totalInteractionCount);
		}
		if (processors != null)
		{
			Array.Clear(processors, 0, state.totalProcessorCount);
		}
		if (composites != null)
		{
			Array.Clear(composites, 0, state.totalCompositeCount);
		}
		if (controls != null)
		{
			Array.Clear(controls, 0, state.totalControlCount);
		}
		state.maps = null;
		state.interactions = null;
		state.processors = null;
		state.composites = null;
		state.controls = null;
	}

	public unsafe void AddActionMap(InputActionMap map)
	{
		InputAction[] actions = map.m_Actions;
		InputBinding[] bindings = map.m_Bindings;
		int num = ((bindings != null) ? bindings.Length : 0);
		int num2 = ((actions != null) ? actions.Length : 0);
		int num3 = totalMapCount;
		int num4 = totalActionCount;
		int num5 = totalBindingCount;
		int controlStartIndex = totalControlCount;
		int num6 = totalInteractionCount;
		int num7 = totalProcessorCount;
		int num8 = totalCompositeCount;
		InputActionState.UnmanagedMemory unmanagedMemory = default;
		unmanagedMemory.Allocate(totalMapCount + 1, totalActionCount + num2, totalBindingCount + num, interactionCount: totalInteractionCount, compositeCount: totalCompositeCount, controlCount: totalControlCount);
		if (memory.isAllocated)
		{
			unmanagedMemory.CopyDataFrom(memory);
		}
		int num9 = -1;
		int num10 = -1;
		int currentCompositePartCount = 0;
		int num11 = -1;
		InputAction inputAction = null;
		InputBinding? inputBinding = map.m_BindingMask;
		ReadOnlyArray<InputDevice>? devices = map.devices;
		bool flag = map.m_SingletonAction != null;
		InputControlList<InputControl> matches = new InputControlList<InputControl>(Allocator.Temp);
		try
		{
			for (int i = 0; i < num; i++)
			{
				InputActionState.BindingState* bindingStates = unmanagedMemory.bindingStates;
				ref InputBinding reference = ref bindings[i];
				int num12 = num5 + i;
				bool isComposite = reference.isComposite;
				bool flag2 = !isComposite && reference.isPartOfComposite;
				InputActionState.BindingState* ptr = bindingStates + num12;
				try
				{
					int num13 = 0;
					int num14 = -1;
					int num15 = -1;
					int actionIndex = -1;
					int partIndex = -1;
					int num16 = 0;
					int num17 = 0;
					int num18 = 0;
					if (flag2 && num9 == -1)
					{
						throw new InvalidOperationException($"Binding '{reference}' is marked as being part of a composite but the preceding binding is not a composite");
					}
					int num19 = -1;
					string action = reference.action;
					InputAction inputAction2 = null;
					if (!flag2)
					{
						if (flag)
						{
							num19 = 0;
						}
						else if (!string.IsNullOrEmpty(action))
						{
							num19 = map.FindActionIndex(action);
						}
						if (num19 != -1)
						{
							inputAction2 = actions[num19];
						}
					}
					else
					{
						num19 = num11;
						inputAction2 = inputAction;
					}
					if (isComposite)
					{
						num9 = num12;
						inputAction = inputAction2;
						num11 = num19;
					}
					string effectivePath = reference.effectivePath;
					bool flag3 = string.IsNullOrEmpty(effectivePath) || inputAction2 == null || (!isComposite && bindingMask.HasValue && !bindingMask.Value.Matches(ref reference, InputBinding.MatchOptions.EmptyGroupMatchesAny)) || (!isComposite && inputBinding.HasValue && !inputBinding.Value.Matches(ref reference, InputBinding.MatchOptions.EmptyGroupMatchesAny)) || (!isComposite && inputAction2 != null && inputAction2.m_BindingMask.HasValue && !inputAction2.m_BindingMask.Value.Matches(ref reference, InputBinding.MatchOptions.EmptyGroupMatchesAny));
					if (!flag3 && !isComposite)
					{
						num13 = memory.controlCount + matches.Count;
						if (devices.HasValue)
						{
							ReadOnlyArray<InputDevice> value = devices.Value;
							for (int j = 0; j < value.Count; j++)
							{
								InputDevice inputDevice = value[j];
								if (inputDevice.added)
								{
									num16 += InputControlPath.TryFindControls(inputDevice, effectivePath, 0, ref matches);
								}
							}
						}
						else
						{
							num16 = InputSystem.FindControls(effectivePath, ref matches);
						}
						if (num16 > 0)
						{
							for (int k = 0; k < i; k++)
							{
								ref InputActionState.BindingState reference2 = ref bindingStates[num5 + k];
								if (reference2.controlCount == 0 || reference2.actionIndex != num4 + num19)
								{
									continue;
								}
								for (int l = 0; l < num16; l++)
								{
									InputControl item = matches[num13 + l - memory.controlCount];
									if (matches.IndexOf(item, reference2.controlStartIndex - memory.controlCount, reference2.controlCount) != -1)
									{
										matches.RemoveAt(num13 + l - memory.controlCount);
										num16--;
										l--;
									}
								}
							}
						}
						if (num16 == 0)
						{
							flag3 = true;
						}
					}
					if (!flag3)
					{
						string effectiveProcessors = reference.effectiveProcessors;
						if (!string.IsNullOrEmpty(effectiveProcessors))
						{
							num15 = ResolveProcessors(effectiveProcessors);
							if (num15 != -1)
							{
								num18 = totalProcessorCount - num15;
							}
						}
						if (!string.IsNullOrEmpty(inputAction2.m_Processors))
						{
							int num20 = ResolveProcessors(inputAction2.m_Processors);
							if (num20 != -1)
							{
								if (num15 == -1)
								{
									num15 = num20;
								}
								num18 += totalProcessorCount - num20;
							}
						}
						string effectiveInteractions = reference.effectiveInteractions;
						if (!string.IsNullOrEmpty(effectiveInteractions))
						{
							num14 = ResolveInteractions(effectiveInteractions);
							if (num14 != -1)
							{
								num17 = totalInteractionCount - num14;
							}
						}
						if (!string.IsNullOrEmpty(inputAction2.m_Interactions))
						{
							int num21 = ResolveInteractions(inputAction2.m_Interactions);
							if (num21 != -1)
							{
								if (num14 == -1)
								{
									num14 = num21;
								}
								num17 += totalInteractionCount - num21;
							}
						}
						if (isComposite)
						{
							InputBindingComposite value2 = InstantiateBindingComposite(reference.path);
							num10 = ArrayHelpers.AppendWithCapacity(ref composites, ref totalCompositeCount, value2);
							num13 = memory.controlCount + matches.Count;
						}
						else if (!flag2 && num9 != -1)
						{
							currentCompositePartCount = 0;
							num9 = -1;
							num10 = -1;
							inputAction = null;
							num11 = -1;
						}
					}
					if (flag2 && num9 != -1 && num16 > 0)
					{
						if (string.IsNullOrEmpty(reference.name))
						{
							throw new InvalidOperationException($"Binding '{reference}' that is part of composite '{composites[num10]}' is missing a name");
						}
						partIndex = AssignCompositePartIndex(composites[num10], reference.name, ref currentCompositePartCount);
						bindingStates[num9].controlCount += num16;
						actionIndex = bindingStates[num9].actionIndex;
					}
					else if (num19 != -1)
					{
						actionIndex = num4 + num19;
					}
					*ptr = new InputActionState.BindingState
					{
						controlStartIndex = num13,
						controlCount = num16,
						interactionStartIndex = num14,
						interactionCount = num17,
						processorStartIndex = num15,
						processorCount = num18,
						isComposite = isComposite,
						isPartOfComposite = reference.isPartOfComposite,
						partIndex = partIndex,
						actionIndex = actionIndex,
						compositeOrCompositeBindingIndex = (isComposite ? num10 : num9),
						mapIndex = totalMapCount,
						wantsInitialStateCheck = (inputAction2?.wantsInitialStateCheck ?? false)
					};
				}
				catch (Exception ex)
				{
					Debug.LogError($"{ex.GetType().Name} while resolving binding '{reference}' in action map '{map}'");
					Debug.LogException(ex);
					if (ex.IsExceptionIndicatingBugInCode())
					{
						throw;
					}
				}
			}
			int count = matches.Count;
			int num22 = memory.controlCount + count;
			if (unmanagedMemory.interactionCount != totalInteractionCount || unmanagedMemory.compositeCount != totalCompositeCount || unmanagedMemory.controlCount != num22)
			{
				InputActionState.UnmanagedMemory unmanagedMemory2 = default;
				unmanagedMemory2.Allocate(unmanagedMemory.mapCount, unmanagedMemory.actionCount, unmanagedMemory.bindingCount, num22, totalInteractionCount, totalCompositeCount);
				unmanagedMemory2.CopyDataFrom(unmanagedMemory);
				unmanagedMemory.Dispose();
				unmanagedMemory = unmanagedMemory2;
			}
			int length = memory.controlCount;
			ArrayHelpers.AppendListWithCapacity(ref controls, ref length, matches);
			for (int m = 0; m < num; m++)
			{
				InputActionState.BindingState* num23 = unmanagedMemory.bindingStates + (num5 + m);
				int controlCount = num23->controlCount;
				int controlStartIndex2 = num23->controlStartIndex;
				for (int n = 0; n < controlCount; n++)
				{
					unmanagedMemory.controlIndexToBindingIndex[controlStartIndex2 + n] = num5 + m;
				}
			}
			for (int num24 = memory.interactionCount; num24 < unmanagedMemory.interactionCount; num24++)
			{
				unmanagedMemory.interactionStates[num24].phase = InputActionPhase.Waiting;
			}
			int num25 = memory.bindingCount;
			for (int num26 = 0; num26 < num2; num26++)
			{
				InputAction inputAction3 = actions[num26];
				int num27 = (inputAction3.m_ActionIndexInState = num4 + num26);
				int num28 = num25;
				int num29 = 0;
				int num30 = 0;
				for (int num31 = 0; num31 < num; num31++)
				{
					int num32 = num5 + num31;
					InputActionState.BindingState* ptr2 = unmanagedMemory.bindingStates + num32;
					if (ptr2->actionIndex != num27 || ptr2->isPartOfComposite)
					{
						continue;
					}
					unmanagedMemory.actionBindingIndices[num25] = (ushort)num32;
					num25++;
					num29++;
					if (ptr2->isComposite)
					{
						if (ptr2->controlCount > 0)
						{
							num30++;
						}
					}
					else
					{
						num30 += ptr2->controlCount;
					}
				}
				unmanagedMemory.actionBindingIndicesAndCounts[num27 * 2] = (ushort)num28;
				unmanagedMemory.actionBindingIndicesAndCounts[num27 * 2 + 1] = (ushort)num29;
				bool flag4 = inputAction3.type == InputActionType.PassThrough;
				bool isButton = inputAction3.type == InputActionType.Button;
				bool mayNeedConflictResolution = !flag4 && num30 > 1;
				unmanagedMemory.actionStates[num27] = new InputActionState.TriggerState
				{
					phase = InputActionPhase.Disabled,
					mapIndex = num3,
					controlIndex = -1,
					interactionIndex = -1,
					isPassThrough = flag4,
					isButton = isButton,
					mayNeedConflictResolution = mayNeedConflictResolution
				};
			}
			unmanagedMemory.mapIndices[num3] = new InputActionState.ActionMapIndices
			{
				actionStartIndex = num4,
				actionCount = num2,
				controlStartIndex = controlStartIndex,
				controlCount = count,
				bindingStartIndex = num5,
				bindingCount = num,
				interactionStartIndex = num6,
				interactionCount = totalInteractionCount - num6,
				processorStartIndex = num7,
				processorCount = totalProcessorCount - num7,
				compositeStartIndex = num8,
				compositeCount = totalCompositeCount - num8
			};
			map.m_MapIndexInState = num3;
			int count2 = memory.mapCount;
			ArrayHelpers.AppendWithCapacity(ref maps, ref count2, map, 4);
			memory.Dispose();
			memory = unmanagedMemory;
		}
		catch (Exception)
		{
			unmanagedMemory.Dispose();
			throw;
		}
		finally
		{
			matches.Dispose();
		}
	}

	private int ResolveInteractions(string interactionString)
	{
		if (!NameAndParameters.ParseMultiple(interactionString, ref m_Parameters))
		{
			return -1;
		}
		int result = totalInteractionCount;
		for (int i = 0; i < m_Parameters.Count; i++)
		{
			Type type = InputInteraction.s_Interactions.LookupTypeRegistration(m_Parameters[i].name);
			if (type == null)
			{
				throw new InvalidOperationException("No interaction with name '" + m_Parameters[i].name + "' (mentioned in '" + interactionString + "') has been registered");
			}
			if (!(Activator.CreateInstance(type) is IInputInteraction inputInteraction))
			{
				throw new InvalidOperationException("Interaction '" + m_Parameters[i].name + "' (mentioned in '" + interactionString + "') is not an IInputInteraction");
			}
			NamedValue.ApplyAllToObject(inputInteraction, m_Parameters[i].parameters);
			ArrayHelpers.AppendWithCapacity(ref interactions, ref totalInteractionCount, inputInteraction);
		}
		return result;
	}

	private int ResolveProcessors(string processorString)
	{
		if (!NameAndParameters.ParseMultiple(processorString, ref m_Parameters))
		{
			return -1;
		}
		int result = totalProcessorCount;
		for (int i = 0; i < m_Parameters.Count; i++)
		{
			Type type = InputProcessor.s_Processors.LookupTypeRegistration(m_Parameters[i].name);
			if (type == null)
			{
				throw new InvalidOperationException("No processor with name '" + m_Parameters[i].name + "' (mentioned in '" + processorString + "') has been registered");
			}
			if (!(Activator.CreateInstance(type) is InputProcessor inputProcessor))
			{
				throw new InvalidOperationException("Type '" + type.Name + "' registered as processor called '" + m_Parameters[i].name + "' (mentioned in '" + processorString + "') is not an InputProcessor");
			}
			NamedValue.ApplyAllToObject(inputProcessor, m_Parameters[i].parameters);
			ArrayHelpers.AppendWithCapacity(ref processors, ref totalProcessorCount, inputProcessor);
		}
		return result;
	}

	private static InputBindingComposite InstantiateBindingComposite(string nameAndParameters)
	{
		NameAndParameters nameAndParameters2 = NameAndParameters.Parse(nameAndParameters);
		Type type = InputBindingComposite.s_Composites.LookupTypeRegistration(nameAndParameters2.name);
		if (type == null)
		{
			throw new InvalidOperationException("No binding composite with name '" + nameAndParameters2.name + "' has been registered");
		}
		if (!(Activator.CreateInstance(type) is InputBindingComposite inputBindingComposite))
		{
			throw new InvalidOperationException("Registered type '" + type.Name + "' used for '" + nameAndParameters2.name + "' is not an InputBindingComposite");
		}
		NamedValue.ApplyAllToObject(inputBindingComposite, nameAndParameters2.parameters);
		return inputBindingComposite;
	}

	private static int AssignCompositePartIndex(object composite, string name, ref int currentCompositePartCount)
	{
		Type type = composite.GetType();
		FieldInfo field = type.GetField(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			throw new InvalidOperationException($"Cannot find public field '{name}' used as parameter of binding composite '{composite}' of type '{type}'");
		}
		if (field.FieldType != typeof(int))
		{
			throw new InvalidOperationException($"Field '{name}' used as a parameter of binding composite '{composite}' must be of type 'int' but is of type '{type.Name}' instead");
		}
		int num = (int)field.GetValue(composite);
		if (num == 0)
		{
			num = ++currentCompositePartCount;
			field.SetValue(composite, num);
		}
		return num;
	}
}
