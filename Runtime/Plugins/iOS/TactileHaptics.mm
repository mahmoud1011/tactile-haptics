#import <UIKit/UIKit.h>

// UIKit generators are main-queue confined. No private hardware probing.
static UISelectionFeedbackGenerator *selection;
static UIImpactFeedbackGenerator *light;
static UIImpactFeedbackGenerator *medium;
static UIImpactFeedbackGenerator *heavy;
static UINotificationFeedbackGenerator *notification;
static BOOL suspended = NO;
static BOOL observing = NO;

static void ReleaseGenerators() {
    selection = nil; light = nil; medium = nil; heavy = nil; notification = nil;
}

static void ObserveLifecycle() {
    if (observing) return;
    observing = YES;
    NSNotificationCenter *center = [NSNotificationCenter defaultCenter];
    [center addObserverForName:UIApplicationWillResignActiveNotification object:nil
        queue:[NSOperationQueue mainQueue] usingBlock:^(NSNotification *note) {
            (void)note; ReleaseGenerators();
        }];
}

extern "C" int TFH_Play(int preset) {
    if (preset < 0 || preset > 6) return 5;
    __block int result = 5;
    void (^play)(void) = ^{
        if (suspended || [UIApplication sharedApplication].applicationState != UIApplicationStateActive) {
            result = 1; return;
        }
        if (@available(iOS 10.0, *)) {
            ObserveLifecycle();
            switch (preset) {
                case 0:
                    if (!selection) selection = [[UISelectionFeedbackGenerator alloc] init];
                    [selection prepare]; [selection selectionChanged]; break;
                case 1:
                    if (!light) light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
                    [light prepare]; [light impactOccurred]; break;
                case 2:
                    if (!medium) medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
                    [medium prepare]; [medium impactOccurred]; break;
                case 3:
                    if (!heavy) heavy = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy];
                    [heavy prepare]; [heavy impactOccurred]; break;
                default:
                    if (!notification) notification = [[UINotificationFeedbackGenerator alloc] init];
                    [notification prepare];
                    [notification notificationOccurred:preset == 4 ? UINotificationFeedbackTypeSuccess :
                        preset == 5 ? UINotificationFeedbackTypeWarning : UINotificationFeedbackTypeError];
                    break;
            }
            result = 0;
        } else { result = 3; }
    };
    if ([NSThread isMainThread]) play();
    else dispatch_sync(dispatch_get_main_queue(), play);
    return result;
}

extern "C" void TFH_Suspend() {
    void (^suspend)(void) = ^{ suspended = YES; ReleaseGenerators(); };
    if ([NSThread isMainThread]) suspend(); else dispatch_sync(dispatch_get_main_queue(), suspend);
}

extern "C" void TFH_Resume() {
    void (^resume)(void) = ^{ suspended = NO; };
    if ([NSThread isMainThread]) resume(); else dispatch_sync(dispatch_get_main_queue(), resume);
}
