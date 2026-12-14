FurniTrash | Floating indicators for Unity uGUI
Copy FurniTrashIndicators into Assets. Wait for compilation and click Tools > FurniTrash > Build Indicator. Each run creates a new prefab. No existing canvas or gameplay code is edited.
Drag Indicator.prefab under each customer or machine root. Keep it outside children that flip or rotate. Start local position at (0,1,0), adjust for sprite height. World Space canvas width 1.125 units, height 1 unit at default 0.03125 scale. Try 0.0625 for larger icons. Set Canvas sorting layer above shop sprites if needed.
Hierarchy and PNG mapping
Indicator (Canvas + FurniTrashIndicator)
  Bubble (Bubble.png)
    Icon (Working, Ready, Paused, Wait0 to Wait2, Patient, Hourglass or Urgent)
  Track (Track.png)
    Fill (FillWork, FillCalm, FillLow or FillUrgent, horizontal Filled)
The prefab starts half full for placement. Drag this child onto the indicator field in your existing parent gameplay script. Add this declaration inside that class:
[SerializeField] private FurniTrashIndicator indicator;

Call from your existing methods as appropriate. Variable names below are examples.
On idle or collected: indicator.Hide();
Queued: indicator.ShowWaiting();
During work: indicator.SetProgress(elapsedSeconds / durationSeconds);
Paused: indicator.ShowPaused();
Complete: indicator.ShowReady();
During customer waiting: indicator.SetPatience(secondsLeft / totalSeconds);
On customer departure: indicator.Hide();

Use float seconds with positive duration. Pass values from 0 to 1. At 1 progress automatically shows ready. Patience above 50% is green, through 50% amber, through 25% red. At zero the alert remains until hidden. ShowWaiting animates dots without a bar. Call only one state at a time. Initialize on spawn, including pooled objects. The indicator does not run timers, change inventory or remove customers.
