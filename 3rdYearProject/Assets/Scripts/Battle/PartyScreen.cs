using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartyScreen : MonoBehaviour
{
  // reference to message text
  [SerializeField] Text messageText;

  PartyMemberUI[] memberSlots;
  // cache the list of animals in the party to access them to be selected by the player
  List<Animal> animals;

  // assign memberSlots in a public function init. returns all PartyMemberUI components attached
  // to the child objects of the party screen (don't have to manually assign them from the inspector)
  public void Init()
  {
    memberSlots = GetComponentsInChildren<PartyMemberUI>();
  }

  public void SetPartyData(List<Animal> animals)
  {
    this.animals = animals;

    for (int i = 0; i < memberSlots.Length; i++)
    {
      // SetData for the animal at that index location and if it's empty, get rid of the slot
      if (i < animals.Count)
          memberSlots[i].SetData(animals[i]);
      else
          memberSlots[i].gameObject.SetActive(false);
    }

    messageText.text = "Choose an animal";
  }

  public void UpdateMemberSelection(int selectedMember)
  {
    // loop through all animals and if i = selectedMember then highlight the selection
    for (int i = 0; i < animals.Count; i++)
    {
      if (i == selectedMember)
          memberSlots[i].SetSelected(true);
      else
          memberSlots[i].SetSelected(false);
    }
  }
}
