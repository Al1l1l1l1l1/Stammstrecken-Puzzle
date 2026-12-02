using System;
using System.Collections.Generic;
using System.Linq;
using STP.Application;
using STP.Presentation.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace STP.Presentation.UI
{
    public sealed partial class ProductionGamePresenter
    {
        private StpWorldCamera? worldCamera;
        private StpPresentationMemory? memory;
        private StationProgramme? programme;
        private Action<string>? sound;
        private Action? skipRide;
        private Button? focusedCell;
        private Screen puzzleOrigin=Screen.Home;
        private string lastScene="", gagLine="";
        private bool mailOpen, seasonMailOpen, rareVisit, depotObjects, closedMemory, reducedMotion;
        private int appearanceVersion, depotIndex, ticketIndex=-1, totalsStars, threeStars, revisions;
        private int frameAppearance=-1;
        private string frameScene="";
        private int lastLoading=-1;
        private long lastGeneration=-2;
        private Guid resultAttempt, finaleShown;
        private bool finaleLetters;
        private string? secondLetter;
        private float sceneOpened;
        private string chosenGag="";
        private int lastFlap=-1;
        private bool revisionDesk;
        private readonly List<string> stationProps=new List<string>();
        private string[] previewEquipment=Array.Empty<string>();
        private string[] previewProps=Array.Empty<string>();
        private readonly List<string> depotIds=new List<string>();
        private readonly Dictionary<string,string> panelWords=new Dictionary<string,string>();
        private float swipeStart;
        private bool swipeActive;
        private int? swipePointer;
        private StpVehicle drawnStock;
        private Guid observedAttempt;
        private long? previousBest;
        private long? balanceAtStart;
        private int lastStep;
        private int lastMailCount=-1;
        private string? openLetter;

        public void BindStation(string directory,StationBulletins bulletins,StpWorldCamera? camera,Action skip,Action<string> cue)
        {
            worldCamera=camera;skipRide=skip;sound=cue;
            memory=new StpPresentationMemory(directory);
            programme=new StationProgramme(bulletins);
            var labels=Newtonsoft.Json.Linq.JObject.Parse(bulletins.labels.text);
            foreach(var label in labels.Properties())panelWords[label.Name]=label.Value.ToString();
            Root.AddToClassList("native-station");
            foreach(var id in new[]{"mail-open","home-map","home-daily","home-endless","home-revision","nav-depot","nav-profile","nav-home","puzzle-hint","puzzle-undo","puzzle-reset"}){
                var control=Require<Button>(id);control.Add(new StationControlIcon(id));control.AddToClassList("object-control");}
            Require<Button>("home-map").text=W("interlocking");
            Require<Button>("home-daily").text=W("daily");
            Require<Button>("home-endless").text=W("endless");
            Require<Button>("home-revision").text=W("revision");
            Require<Button>("nav-home").text=W("platform");
            Require<Button>("nav-profile").text=W("id-card");
            Require<Button>("puzzle-reset").text=W("replan");
            Require<Label>("proof-heading").text=W("certificate");
            Require<Button>("depot-prev").tooltip=W("depot-prev");
            Require<Button>("depot-next").tooltip=W("depot-next");
            RegisterPanelGags();
            void Wire(string id,Action callback){var button=Require<Button>(id);actions.Add(id,callback);buttons.Add(id,button);button.clicked+=callback;}
            Wire("mail-open",OpenMail);Wire("mail-close",CloseMail);
            Wire("map-dispatch",()=>{if(ticketIndex>=0&&CanOpen(ticketIndex))OpenPuzzle(ticketIndex);CloseTicket();});
            Wire("depot-prev",()=>SelectDepot(-1));Wire("depot-next",()=>SelectDepot(1));
            Wire("depot-group",()=>{depotObjects=!depotObjects;depotIndex=0;BuildDepotSelection();});
            Wire("result-share",ShareProof);
            buttons["result-share"].text=W("share-title");buttons["map-dispatch"].text=W("dispatch");
            Require<Label>("mail-heading").text=W("inbox");
            var art=Require<VisualElement>("depot-art");
            art.RegisterCallback<PointerDownEvent>(StartSwipe);
            art.RegisterCallback<PointerUpEvent>(FinishSwipe);
            art.RegisterCallback<PointerCancelEvent>(CancelSwipe);
            viewport.RegisterCallback<PointerDownEvent>(TapRide,TrickleDown.TrickleDown);
            SetVisible(Require<Button>("result-share"),UnityEngine.Application.platform==RuntimePlatform.Android && camera!=null);
            homeArt.DrawPreview=false;mapArt.DrawPreview=false;depotArt.DrawPreview=false;resultArt.DrawPreview=false;
            var endlessArt=Root.Q("endless-art")?.Q<RailwayIllustrationElement>();if(endlessArt!=null)endlessArt.DrawPreview=false;
            if(camera!=null)
            {
                endlessPaper=Require<VisualElement>("endless-paper");
                endlessPaper.generateVisualContent+=DrawEndlessPaper;
            }
            BuildDepotSelection();
        }
        private string W(string key)=>panelWords.TryGetValue(key,out var label)?label:"";
        public void DeletePresentationMemory(){closedMemory=true;memory?.Delete();}
        private void DisposeStation()
        {
            if(memory==null)return;
            if(endlessPaper!=null)endlessPaper.generateVisualContent-=DrawEndlessPaper;
            var art=Require<VisualElement>("depot-art");
            art.UnregisterCallback<PointerDownEvent>(StartSwipe);art.UnregisterCallback<PointerUpEvent>(FinishSwipe);
            art.UnregisterCallback<PointerCancelEvent>(CancelSwipe);viewport.UnregisterCallback<PointerDownEvent>(TapRide,TrickleDown.TrickleDown);
        }
        private void TapRide(PointerDownEvent evt){if(view?.Phase==DevelopmentPreviewPhase.TrainRide&&!externalUiSuspended&&!IsProductModalOpen)skipRide?.Invoke();}
        private void StartSwipe(PointerDownEvent e){swipeStart=e.position.x;swipeActive=true;swipePointer=e.pointerId;((VisualElement)e.currentTarget).CapturePointer(e.pointerId);}
        private void CancelSwipe(PointerCancelEvent e){swipeActive=false;swipePointer=null;}
        private void FinishSwipe(PointerUpEvent e)
        {
            if(!swipeActive||swipePointer!=e.pointerId)return;
            swipeActive=false;swipePointer=null;((VisualElement)e.currentTarget).ReleasePointer(e.pointerId);
            float delta=e.position.x-swipeStart;if(Mathf.Abs(delta)>28)SelectDepot(delta<0?1:-1);
        }
        private void SelectDepot(int delta)
        {
            if(depotIds.Count==0)return;
            depotIndex=(depotIndex+delta+depotIds.Count)%depotIds.Count;appearanceVersion++;UpdateDepot();
        }
        private void BuildDepotSelection()
        {
            depotIds.Clear();
            if(assetCatalog!=null)foreach(var item in assetCatalog.CosmeticAssets)
                if(item.id.StartsWith("obj-",StringComparison.Ordinal)==depotObjects)depotIds.Add(item.id);
            depotIndex=0;appearanceVersion++;UpdateDepot();
        }
        private void UpdateDepot()
        {
            if(memory==null||depotIds.Count==0)return;
            var id=depotIds[depotIndex];
            foreach(var entry in cosmeticButtons)SetVisible(Require<VisualElement>("cosmetic-"+entry.Key),entry.Key==id);
            buttons["depot-group"].text=W(depotObjects?"train-yard":"improvements");
            Require<Label>("depot-current-name").text=L("cosmetic."+id+".title");
            Require<Label>("depot-current-body").text=programme!.Depot.TryGetValue(id,out var line)?line:L("depot.body");
        }
        private void CloseTicket(){ticketIndex=-1;SetVisible(Require<VisualElement>("map-ticket"),false);}
        private void SelectTicket(int index)
        {
            if(model==null)return;
            ticketIndex=index;var item=model.Puzzles[index];
            var text=campaignText?.Resolve(index,L("section."+index/48),L("route."+index/12));
            int stars=readCampaignRecord?.Invoke(index).Stars??0;
            Require<Label>("map-selection").text=$"{text?.Title}  ·  {item.Width}×{item.Height}  {new string('★',stars)}";
            buttons["map-dispatch"].text=CampaignAction(index,"dispatch");
            SetVisible(Require<VisualElement>("map-ticket"),true);
        }

        private string ResumeAction(string? mode) => mode switch
        {
            "PRACTICE" => W("resume-practice"),
            "REVISION" => W("resume-revision"),
            "ENDLESS" => W("resume-endless"),
            _ => L("resume")
        };

        private string CampaignAction(int index,string fresh)
        {
            string? savedMode=model?.DraftModeForPuzzle(index);
            if(savedMode!=null)return ResumeAction(savedMode);
            return IsCleared(index)?W(SeasonComplete?"start-revision":"start-practice"):W(fresh);
        }

        private Button? pulsingNode;
        private VisualElement? endlessPaper;
        private Rect endlessOpening;
        private float mapPulseStart;
        private bool wasDaily;
        private void RegisterPanelGags()
        {
            var board=Require<Label>("daily-flaps");
            board.schedule.Execute(()=>{
                if(disposed||programme==null)return;
                bool open=Require<VisualElement>("daily-overlay").style.display.value==DisplayStyle.Flex;
                if(open&&!wasDaily){
                    board.text=W("daily");sound?.Invoke("Flap");
                    if(!reducedMotion)for(int i=0;i<4;i++){
                        int flip=i;board.schedule.Execute(()=>{
                            if(disposed||!wasDaily)return;
                            board.text=flip%2==0?W("daily-flaps"):W("daily");
                            sound?.Invoke("Flap");
                        }).StartingIn((i+1)*140);
                    }
                }
                wasDaily=open;
            }).Every(170);
        }
        private void UpdateLoading()
        {
            if(StartupPhase!=SavedStartupPhase.Loading||programme==null||programme.Voice.loading.Length==0)return;
            int slot=Mathf.FloorToInt(Time.unscaledTime/2.5f)%programme.Voice.loading.Length;
            if(slot!=lastLoading){lastLoading=slot;Require<Label>("startup-message").text=programme.Voice.loading[slot];}
        }
        private void OpenMail()
        {
            if(memory==null||productPanels.IsModalOpen||postgamePanels.IsModalOpen||pending!=null)return;
            mailOpen=true;seasonMailOpen=false;secondLetter=null;openLetter=null;
            SetVisible(Require<VisualElement>("mail-overlay"),true);DrawMail();
            (Require<ScrollView>("mail-envelopes").Q<Button>(className:"envelope")??buttons["mail-close"]).Focus();
        }
        private void CloseMail()
        {
            if(secondLetter!=null)
            {
                var next=programme!.Mails.FirstOrDefault(m=>m.id==secondLetter);
                secondLetter=null;
                if(next!=null){ReadMail(next);return;}
            }
            if(openLetter!=null&&!seasonMailOpen)
            {
                var previous=openLetter;
                openLetter=null;DrawMail();
                Require<ScrollView>("mail-envelopes").Q<Button>(previous)?.Focus();
                return;
            }
            mailOpen=false;openLetter=null;
            SetVisible(Require<VisualElement>("mail-overlay"),false);
            buttons[seasonMailOpen?"result-home":"mail-open"].Focus();
            seasonMailOpen=false;
        }
        private bool Received(StationProgramme.Mail m)=>m.trigger=="RANDOM_CIRCULAR"?memory!.State.circularIds.Contains(m.id):memory!.State.firedTriggers.Contains(m.trigger);
        private void DrawMail()
        {
            var tray=Require<ScrollView>("mail-envelopes");
            var letter=Require<Label>("mail-letter");
            var mails=programme!.Mails;
            var selected=mails.FirstOrDefault(m=>m.id==openLetter);
            tray.Clear();SetVisible(tray,selected==null);SetVisible(letter,selected!=null);
            if(selected==null)
            {
                foreach(var mail in mails.Where(Received))
                {
                    var button=new Button(()=>ReadMail(mail)){name=mail.id,text=mail.subject};
                    button.AddToClassList("envelope");
                    button.EnableInClassList("sealed",!memory!.State.readMailIds.Contains(mail.id));tray.Add(button);
                }
                letter.text=string.Empty;
            }
            else letter.text=selected.from+"\n"+selected.subject+"\n\n"+string.Join(" ",selected.body)+(string.IsNullOrEmpty(selected.ps)?"":"\n\nP.S. "+selected.ps);
            buttons["mail-close"].text=W(secondLetter!=null?"mail-next":selected!=null&&!seasonMailOpen?"mail-back":"mail-close");
            UpdateBadge();
        }
        private void ReadMail(StationProgramme.Mail mail){memory!.Read(mail.id);openLetter=mail.id;DrawMail();buttons["mail-close"].Focus();}
        private void UpdateBadge()
        {
            int count=programme!.Mails.Count(m=>Received(m)&&!memory!.State.readMailIds.Contains(m.id));
            if(lastMailCount==count)return;
            lastMailCount=count;buttons["mail-open"].text=W("inbox")+(count>0?"  ● "+count:"");
        }

        private void ObserveProgress(long generation,int clears)
        {
            if(lastGeneration==generation)return;lastGeneration=generation;
            var mem=memory!;mem.Fire("FIRST_START");
            if(clears>=3)mem.Fire("AFTER_PUZZLE_3");
            foreach(int n in new[]{10,50,100})if(clears>=n)mem.Fire("CLEARS_"+n);
            var profile=model?.ConfirmedSnapshot?.Payload;
            if(profile!=null){
                totalsStars=profile.Levels.Sum(v=>v.StarsHighWater);threeStars=profile.Levels.Count(v=>v.StarsHighWater==3);
                revisions=profile.Levels.Count(v=>v.RevisionBestElapsedMs.HasValue);
                if(threeStars>0)mem.Fire("FIRST_THREE_STARS");
                var knownProps=new List<string>();
                foreach(var owned in profile.Inventory.Ownership)
                {
                    if(owned is PurchasedOwnership)mem.Fire("FIRST_PURCHASE");
                    if(owned.ItemType=="WAGON")mem.Fire("FIRST_WAGON");
                    var prop=RailwayCosmeticElement.ModuleForItem(owned.ItemId);if(prop!=null)knownProps.Add(prop);
                }
                reducedMotion=profile.Settings.Accessibility?.ReducedMotion==true;worldCamera?.SetReducedMotion(reducedMotion);
                if(!stationProps.SequenceEqual(knownProps)){stationProps.Clear();stationProps.AddRange(knownProps);appearanceVersion++;}
            }
            if(SeasonComplete){mem.Fire("SEASON_END_PRESS");mem.Fire("SEASON_END_LEAD");mem.Fire("ENDLESS_UNLOCKED");mem.Fire("REVISION_UNLOCKED");}
            var voice=programme!.Voice;
            Require<Label>("profile-rank").text=voice.ranks.Where(r=>r.minStars<=totalsStars).OrderByDescending(r=>r.minStars).FirstOrDefault()?.title??"";
            Require<Label>("profile-jubilees").text=string.Join("\n",voice.jubilees.Where(j=>JubileeEarned(j.condition,clears)).Select(j=>j.text));
            Require<Label>("profile-deadline").text=string.Format(W("years-shifted"),mem.State.deadlineShiftYears);
            platformTitle=CampaignTitle(NextIndex);
            UpdateBadge();
        }

        private string CampaignTitle(int index)
        {
            var puzzle=model!.Puzzles[index];
            var display=campaignText?.Resolve(index,L("section."+index/48),L("route."+index/12));
            return $"{display?.Title}  ·  {puzzle.Width}×{puzzle.Height}";
        }
        private bool JubileeEarned(string condition,int clears)
        {
            if(condition=="SEASON_COMPLETE")return SeasonComplete;
            int split=condition.LastIndexOf('_');if(split<0||!int.TryParse(condition.Substring(split+1),out int goal))return false;
            var profile=model?.ConfirmedSnapshot?.Payload;
            int count=condition.Substring(0,split) switch{
                "CLEARS"=>clears,"STARS"=>totalsStars,"THREE_STARS"=>threeStars,"RESETS"=>memory!.State.deadlineShiftYears/2,
                "DEPOT_ITEMS"=>profile?.Inventory.Ownership.Count??0,"WAGONS"=>profile?.Inventory.Ownership.Count(o=>o.ItemType=="WAGON")??0,
                "ENDLESS"=>profile?.Endless.EconomyReceipts.Count??0,"REVISION"=>revisions,_=>0};
            return count>=goal;
        }
        private string platformTitle="";
        private void RefreshStation()
        {
            if(memory==null||programme==null||model==null||closedMemory)return;
            var progress=model.State.Progress;
            ObserveProgress(progress?.Generation??-1,progress?.FirstClearCount??0);
            string scene=screen switch{Screen.Map=>"Map",Screen.Depot=>"Depot",Screen.Profile=>"Profile",Screen.Puzzle=>"Puzzle",_=>model.State.CanCreateProfile?"Office":"Platform"};
            if(postgamePanels.IsModalOpen&&Require<VisualElement>("endless-overlay").style.display.value==DisplayStyle.Flex)scene="Endless";
            int zone=(screen==Screen.Map?Math.Max(0,mapStart):screen==Screen.Puzzle&&CurrentCampaignIndex>=0?CurrentCampaignIndex:NextIndex)/48;
            bool finale=scene=="Puzzle"&&CurrentCampaignIndex==239&&SeasonComplete&&view?.Phase==DevelopmentPreviewPhase.Results&&activePuzzleMode?.Invoke()=="FIRST_RUN";
            if(finale)scene="Finale";
            if(scene=="Map"&&revisionDesk)scene="Revision";
            if(scene!=lastScene)
            {
                Require<VisualElement>("home-screen").EnableInClassList("home-screen--office",scene=="Office");
                Root.EnableInClassList("endless-camera-open",scene=="Endless"&&worldCamera!=null);
                lastScene=scene;sceneOpened=Time.unscaledTime;lastFlap=-1;if(scene!="Map"&&scene!="Revision")CloseTicket();
                if(scene=="Finale"&&view!=null&&finaleShown!=view.AttemptId){
                    finaleShown=view.AttemptId;finaleLetters=true;
                    SetVisible(Require<VisualElement>("result-panel"),false);
                }
                if(scene!="Puzzle"){rareVisit=memory.Visit()&&!reducedMotion;ChooseGag(scene,zone);}
                if(scene=="Depot"){memory.Fire("FIRST_DEPOT");UpdateDepot();}
                if(scene=="Office"){
                    var welcome=programme.Mails.FirstOrDefault(m=>m.trigger=="FIRST_START");
                    if(welcome!=null){memory.Read(welcome.id);var card=Require<VisualElement>("home-mail");
                        card.Q<Label>(className:"mail-from").text=welcome.from;card.Q<Label>(className:"mail-subject").text=welcome.subject;
                        card.Q<Label>(className:"mail-body").text=string.Join(" ",welcome.body);card.Q<Label>(className:"mail-ps").text=string.IsNullOrEmpty(welcome.ps)?"":"P.S. "+welcome.ps;}
                }
                if(scene=="Platform"){CheckCircular();UpdateBadge();}
                if(scene=="Map"||scene=="Revision")
                {
                    mapPulseStart=Time.unscaledTime;
                    Require<Label>("map-heading").text=scene=="Revision"?W("revision"):L("map.heading");
                }
            }
            if(finale){
                bool showing=Time.unscaledTime-sceneOpened<(reducedMotion?0:3.8f);
                SetVisible(Require<VisualElement>("result-panel"),!showing);
                if(!showing&&finaleLetters){finaleLetters=false;ShowSeasonPost();}
            }
            if(scene=="Puzzle"&&CurrentCampaignIndex>=0)memory.Fire("WORLD_ENTER_"+(zone+1));
            var sign=programme.Voice.deadlineSign;int year=2028+memory.State.deadlineShiftYears;
            string deadline=sign.title+"  ·  "+sign.line.Replace("{year}",year.ToString())+" "+sign.note;
            var stationTag=Require<Label>("station-gag");
            bool clockOnly=scene=="Platform"&&chosenGag=="gag-clock";
            stationTag.EnableInClassList("clock-caption",clockOnly);
            stationTag.text=clockOnly?string.Empty:scene=="Office"||string.IsNullOrEmpty(gagLine)?deadline:gagLine;
            bool mapOpen=scene=="Map"||scene=="Revision";
            var current=mapOpen&&!reducedMotion&&NextIndex>=mapStart&&NextIndex<mapStart+nodes.Length?nodes[NextIndex-mapStart]:null;
            if(pulsingNode!=current&&pulsingNode!=null)pulsingNode.style.backgroundColor=StyleKeyword.Null;
            pulsingNode=current;
            if(current!=null)
                current.style.backgroundColor=Color.Lerp(new Color(.56f,.08f,.13f),new Color(.76f,.14f,.21f),.5f+.5f*Mathf.Sin((Time.unscaledTime-mapPulseStart)*3));
            var mapNote=Require<Label>("map-gag");
            mapNote.text=scene=="Revision"?W("revision-guidance"):gagLine;
            SetVisible(mapNote,!string.IsNullOrWhiteSpace(mapNote.text));
            Require<VisualElement>("map-nodes").EnableInClassList("filing-cabinet",scene=="Revision");
            Require<Label>("endless-deadline").text=sign.endless;
            if(scene=="Office"||scene=="Platform")
            {
                bool resume=view?.Phase==DevelopmentPreviewPhase.Editing;
                bool nextRevision=SeasonComplete&&view?.Phase==DevelopmentPreviewPhase.Results&&CurrentCampaignIndex>=0&&CurrentCampaignIndex<239&&CanOpen(CurrentCampaignIndex+1);
                var homeTitle=resume?CurrentPuzzleTitle():nextRevision?CampaignTitle(CurrentCampaignIndex+1):
                    SeasonComplete?W("platform-complete"):platformTitle;
                Require<Label>("home-route").text=homeTitle;
                if(resume)Require<Label>("home-section").text=CurrentCampaignIndex>=0?L("section."+CurrentCampaignIndex/48):W("endless");
                if(nextRevision)Require<Label>("home-section").text=L("section."+(CurrentCampaignIndex+1)/48);
                buttons["home-play"].text=scene=="Office"?W("accept"):resume?ResumeAction(activePuzzleMode?.Invoke()):
                    nextRevision?CampaignAction(CurrentCampaignIndex+1,"next"):
                    SeasonComplete?(CurrentCampaignIndex<0&&view?.Phase==DevelopmentPreviewPhase.Results&&endlessProfile?.Invoke()!=null?W("again"):L("endless.open")):
                    CampaignAction(NextIndex,"dispatch");
            }
            SetVisible(buttons["mail-open"],scene!="Office");
            if(scene=="Depot")UpdateDepotText();
            if((scene=="Puzzle"||finale)&&view!=null)RefreshBoardText();
            if(worldCamera!=null)
            {
                var area=scene switch{"Finale"=>viewport,"Puzzle"=>Grid?.Board,"Map"=>mapArt.parent,"Revision"=>mapArt.parent,"Depot"=>depotArt.parent,"Endless"=>Root.Q("endless-art"),"Profile"=>Root.Q("profile-screen"),_=>homeArt.parent};
                if(area==null||area.panel==null)return;
                if(scene=="Endless")UpdateEndlessOpening(area);
                if(frameAppearance!=appearanceVersion||frameScene!=scene)
                {
                    frameAppearance=appearanceVersion;frameScene=scene;
                    var items=new List<string>(selectedCosmetics);previewProps=stationProps.ToArray();
                    if(scene=="Depot"&&depotIds.Count>0){
                        var id=depotIds[depotIndex];string family=id.Split('-')[0]+"-";
                        if(family=="train-"||family=="livery-")items.RemoveAll(v=>v.StartsWith(family,StringComparison.Ordinal));
                        if(family=="wagon-"&&!items.Contains(id)&&items.Count(v=>v.StartsWith(family,StringComparison.Ordinal))>=3)items.Remove(items.Last(v=>v.StartsWith(family,StringComparison.Ordinal)));
                        if(!items.Contains(id))items.Add(id);
                        var prop=RailwayCosmeticElement.ModuleForItem(id);if(prop!=null)previewProps=new[]{prop};
                    }
                    previewEquipment=items.ToArray();drawnStock=StpKit.Resolve(selectedCosmetics);
                }
                var board=scene=="Puzzle"?view:null;
                bool covered=scene=="Depot"&&depotIds.Count>0&&depotIds[depotIndex].StartsWith("train-",StringComparison.Ordinal)&&ownsCosmetic?.Invoke(depotIds[depotIndex])==false;
                worldCamera.SetStage(scene,zone,board,frameAppearance,previewEquipment,previewProps,covered,memory.State.menuVisits,!reducedMotion&&rareVisit&&chosenGag=="gag-through");
                if(board!=null&&(!ReferenceEquals(drawnBoard,board)||drawnRevision!=board.Revision||drawnPhase!=board.Phase))
                {worldCamera.SyncBoard();drawnBoard=board;drawnRevision=board.Revision;drawnPhase=board.Phase;}
                var panel=area.panel.visualTree;
                worldCamera.Frame(area.worldBound,panel.layout.size);
                string timetable=GagTimetable(scene);
                worldCamera.UpdateSign(sign.title,scene=="Endless"?sign.endless:sign.line.Replace("{year}",year.ToString()),year,finale?W("network-open"):timetable);
            }
        }
        // The station camera renders behind UI Toolkit. Leave only its visible diorama uncovered.
        private void UpdateEndlessOpening(VisualElement art)
        {
            if(endlessPaper==null)return;
            var viewport=Require<ScrollView>("endless-scroll").contentViewport.worldBound;
            var bounds=art.worldBound;
            var topLeft=endlessPaper.WorldToLocal(Vector2.Max(viewport.min,bounds.min));
            var bottomRight=endlessPaper.WorldToLocal(Vector2.Min(viewport.max,bounds.max));
            var min=Vector2.Max(endlessPaper.contentRect.min,topLeft);
            var max=Vector2.Min(endlessPaper.contentRect.max,bottomRight);
            var opening=min.x<max.x&&min.y<max.y?Rect.MinMaxRect(min.x,min.y,max.x,max.y):Rect.zero;
            if(opening==endlessOpening)return;
            endlessOpening=opening;endlessPaper.MarkDirtyRepaint();
        }

        private void DrawEndlessPaper(MeshGenerationContext context)
        {
            var paper=endlessPaper!;
            var rect=paper.contentRect;
            if(!(rect.width>0&&rect.height>0))return;
            var painter=context.painter2D;
            painter.fillColor=paper.resolvedStyle.color;
            void Fill(float left,float top,float right,float bottom)
            {
                if(right<=left||bottom<=top)return;
                painter.BeginPath();painter.MoveTo(new Vector2(left,top));painter.LineTo(new Vector2(right,top));
                painter.LineTo(new Vector2(right,bottom));painter.LineTo(new Vector2(left,bottom));painter.ClosePath();painter.Fill();
            }
            var hole=endlessOpening;
            if(hole.width<=0||hole.height<=0){Fill(rect.xMin,rect.yMin,rect.xMax,rect.yMax);return;}
            Fill(rect.xMin,rect.yMin,rect.xMax,hole.yMin);
            Fill(rect.xMin,hole.yMin,hole.xMin,hole.yMax);
            Fill(hole.xMax,hole.yMin,rect.xMax,hole.yMax);
            Fill(rect.xMin,hole.yMax,rect.xMax,rect.yMax);
        }

        private IReviewPuzzleSession? drawnBoard;private long drawnRevision=-1;private DevelopmentPreviewPhase drawnPhase;
        private void UpdateDepotText(){if(depotIds.Count>0)Require<Label>("depot-current-name").text=L("cosmetic."+depotIds[depotIndex]+".title");}
        private void ChooseGag(string scene,int zone)
        {
            var boardLines=programme!.Voice.boardMessagesRare;
            if(scene=="Platform"&&rareVisit&&memory!.State.menuVisits%2==0&&boardLines.Length>0)
            {
                gagLine=boardLines[(memory.State.menuVisits/2)%boardLines.Length];
                chosenGag="";
                return;
            }
            var possible=programme.Gags.Where(g=>(g.scene=="ALL"||g.scene==scene.ToUpperInvariant()||scene=="Platform"&&g.scene=="WORLD_"+(zone+1))&&(g.kind=="RARE")==rareVisit).ToArray();
            if(possible.Length==0){chosenGag="";gagLine="";return;}
            var gag=possible[(memory!.State.menuVisits/2)%possible.Length];gagLine=gag.line;chosenGag=gag.id;
            if(!string.IsNullOrEmpty(gag.sound))sound?.Invoke(gag.sound);
        }
        private string GagTimetable(string scene)
        {
            if(scene!="Platform")return gagLine;
            if(!rareVisit)return Require<Label>("home-route").text;
            if(chosenGag=="gag-delay"){
                int flap=Mathf.Clamp((int)((Time.unscaledTime-sceneOpened)/1.2f),0,3);
                if(lastFlap!=flap){lastFlap=flap;sound?.Invoke(flap==3?"Sigh":"Flap");}
                return flap==3?gagLine:string.Format(W("delay-minutes"),new[]{5,10,20}[flap]);
            }
            return gagLine;
        }
        private void ShowSeasonPost()
        {
            var first=programme!.Mails.FirstOrDefault(m=>m.trigger=="SEASON_END_PRESS"&&!memory!.State.readMailIds.Contains(m.id));
            var second=programme.Mails.FirstOrDefault(m=>m.trigger=="SEASON_END_LEAD"&&!memory!.State.readMailIds.Contains(m.id));
            if(first==null&&second==null)return;
            OpenMail();if(!mailOpen)return;
            seasonMailOpen=true;secondLetter=first!=null?second?.id:null;ReadMail((first??second)!);
        }
        private void CheckCircular()
        {
            string date=DateTime.Now.ToString("yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture);
            if(memory!.State.lastCircularDate==date||!rareVisit)return;
            var pool=programme!.Mails.Where(m=>m.trigger=="RANDOM_CIRCULAR"&&!Received(m)).ToArray();
            if(pool.Length>0)memory.Circular(date,pool[UnityEngine.Random.Range(0,pool.Length)].id);
        }
        private static long DisplaySeconds(long milliseconds)=>milliseconds/1000+(milliseconds%1000>0?1:0);
        private static string Minutes(long seconds)=>$"{seconds/60}:{seconds%60:00}";
        private void RefreshBoardText()
        {
            var v=view!;int index=CurrentCampaignIndex;
            var voice=programme!.Voice;
            var targets=activePuzzleMode?.Invoke()=="PRACTICE"?null:starTargets?.Invoke(index);
            long elapsed=v.ElapsedAt(clock());long secs=DisplaySeconds(elapsed);
            if (observedAttempt != v.AttemptId)
            {
                var record=index>=0?readCampaignRecord?.Invoke(index):null;
                observedAttempt=v.AttemptId;
                previousBest=record?.FirstRunBestElapsedMs;
                if(record?.RevisionBestElapsedMs is long revisionBest)
                    previousBest=previousBest.HasValue?Math.Min(previousBest.Value,revisionBest):revisionBest;
                balanceAtStart=null;
            }
            if(v.Phase==DevelopmentPreviewPhase.Editing&&model!.State.CanMutate)
                balanceAtStart=model.State.Progress?.BalancePatience;
            Require<Label>("puzzle-phase").text=$"{v.Width}×{v.Height}";
            Require<Label>("puzzle-time").text=Minutes(secs);
            var ticker=Require<Label>("puzzle-title");ticker.text=Require<Label>("puzzle-phase").tooltip;
            Root.EnableInClassList("station-still",reducedMotion);
            if(reducedMotion)
            {
                ticker.style.width=StyleKeyword.Auto;
                ticker.style.translate=new Translate(0,0);
            }
            else if(ticker.layout.width>0){
                float natural=ticker.MeasureTextSize(ticker.text,0,VisualElement.MeasureMode.Undefined,0,VisualElement.MeasureMode.Undefined).x;
                float overflow=Mathf.Max(0,natural-ticker.parent.contentRect.width);
                // Keep the single-line board message inside its fixed aperture.
                float travel=Mathf.Clamp(Mathf.PingPong((Time.unscaledTime-sceneOpened)*23,overflow+38)-19,0,overflow);
                ticker.style.width=Mathf.Max(ticker.parent.contentRect.width,natural+1);
                ticker.style.translate=new Translate(-travel,0);
            }
            Require<Label>("puzzle-targets").text=targets.HasValue?StarTargetText(index)+"  ·  ★ "+W("arrival"):"";
            Require<Label>("puzzle-delay").text=targets.HasValue&&elapsed>targets.Value.three?string.Format(W("target-delay"),Minutes(DisplaySeconds(elapsed-targets.Value.three))):"";
            string hintLabel=L("hint");
            if(CanEdit && hintCreditCount!=null)
            {
                // The board can open before its first durable draft exists.
                // Only a confirmed identity has a displayable credit count.
                try { hintLabel=string.Format(W("hint-button"),hintCreditCount()); }
                catch(ArgumentException) { }
                catch(InvalidOperationException) { }
            }
            buttons["puzzle-hint"].text=hintLabel;
            int step=index+1;var tutorial=voice.tutorial.FirstOrDefault(item=>item.step==step);
            var banner=Require<Label>("tutorial-banner");
            if(v.Phase==DevelopmentPreviewPhase.TrainRide){banner.text=worldCamera?.ReversedOrder==true&&drawnStock.Wagons?.Length>0?W("reversed"):RideAnnouncement(voice.arrivalAnnouncements,index,v.AttemptId);SetVisible(banner,true);}
            else {bool show=v.Phase==DevelopmentPreviewPhase.Editing&&tutorial!=null&&!memory!.State.tutorialStepsDone.Contains(step);
                banner.text=show?tutorial!.text:"";SetVisible(banner,show);}
            if(v.Phase!=DevelopmentPreviewPhase.Results)return;
            int stars=StarsForThisRide();
            Require<Label>("proof-statement").text=programme.Voice.proofOfPunctuality.statements[stars];
            buttons["result-next"].text=index==239&&SeasonComplete?voice.seasonEnd.greyedNext:
                index<0?W("again"):CampaignAction(SeasonComplete?index+1:NextIndex,"next");
            buttons["result-home"].text=W("signal-box");
            SetVisible(buttons["result-next"],index>=0);
            buttons["result-endless"].text=index<0&&endlessProfile?.Invoke()!=null?W("again"):L("endless.open");
            if(resultAttempt==v.AttemptId)return;
            resultAttempt=v.AttemptId;
            if(step==5)memory!.CompleteTutorial(5);
            long delta=targets.HasValue&&stars>0&&stars<3?DisplaySeconds(Math.Max(0,elapsed-(stars==2?targets.Value.three:targets.Value.two))):0;
            Require<Label>("result-star-targets").text=delta>0?string.Format(W("shortfall"),Minutes(delta),stars==2?"★★★":"★★"):"";
            Require<Label>("result-record").text=stars>0&&(!previousBest.HasValue||elapsed<previousBest.Value)&&index>=0?W("record"):"";
            var balance=model!.State.Progress?.BalancePatience??0;
            Celebrate(stars,balanceAtStart??balance,balance);
        }
        private string CurrentPuzzleTitle()
        {
            if(view==null)return platformTitle;
            return Require<Label>("puzzle-title").tooltip+"  ·  "+view.Width+"×"+view.Height;
        }

        private static string RideAnnouncement(string[] lines,int index,Guid attempt)
        {
            if(lines.Length==0)return string.Empty;
            int slot=index>=0?index:(attempt.GetHashCode() & int.MaxValue);
            return lines[slot%lines.Length];
        }

        private int StarsForThisRide()
        {
            if(view==null||view.Phase!=DevelopmentPreviewPhase.Results)return 0;
            if(CurrentCampaignIndex<0)return Mathf.Clamp(model?.State.Progress?.SelectedStars??0,0,3);
            var targets=starTargets?.Invoke(CurrentCampaignIndex);
            return RideStars(activePuzzleMode?.Invoke(),view.ElapsedAt(clock()),targets);
        }

        internal static int RideStars(string? mode,long elapsed,(long two,long three)? targets)
        {
            if(mode=="PRACTICE")return 0;
            if(!targets.HasValue)return 1;
            return elapsed<=targets.Value.three?3:elapsed<=targets.Value.two?2:1;
        }

        private void OnTutorialAction(DevelopmentTool tool,int x,int y)
        {
            if(memory==null||view==null)return;
            lastStep=CurrentCampaignIndex+1;
            bool track=(int)tool>=(int)DevelopmentTool.TrackNS;
            if((lastStep==1&&track)||(lastStep==2&&track&&(view.RowVisible(y)==view.RowTarget(y)||view.ColumnVisible(x)==view.ColumnTarget(x)))||
                (lastStep==3&&tool==DevelopmentTool.EmptyMarker)||(lastStep==4&&tool==DevelopmentTool.OccupiedMarker))
                memory.CompleteTutorial(lastStep);
        }
        public void ShowRide(ProductionTrainRide ride)
        {
            if(worldCamera==null){SetTrainPose(ride.X,ride.Y,ride.AngleDegrees,true);return;}
            var stock=drawnStock.Wagons==null?StpKit.Resolve(selectedCosmetics):drawnStock;
            float d=0;
            for(int i=0;i<=stock.Wagons.Length;i++){
                var position=ride.Behind(d);var dir=ride.Behind(d-.09f)-ride.Behind(d+.09f);
                int car=worldCamera.ReversedOrder?stock.Wagons.Length-i:i;
                worldCamera.TrainPose(car,position,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
                int nextCar=worldCamera.ReversedOrder?car-1:car+1;
                d+=((car==0?StpKit.Length(stock.Type):StpKit.WagonLength)+(nextCar==0?StpKit.Length(stock.Type):StpKit.WagonLength))*.5f+.055f;
            }
        }
    }
}
