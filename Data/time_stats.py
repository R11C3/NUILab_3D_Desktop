"""Mean and standard deviation of task completion time by condition.

Input CSV (one row per participant per task):
    participant_id,condition,task,time_s
    P01,1,1,48
    P01,2,1,32
    ...
`condition` is the flag: 1 or 2.

Usage:
    python time_stats.py times.csv
    python time_stats.py times.csv --labels "Non-assisted" "AI-assisted" --out time_summary.csv

If your column names differ, override them, e.g.:
    python time_stats.py times.csv --participant id --condition cond --task task_no --time seconds

Method: each participant's times are averaged over their tasks first, then the
mean and SD are taken across participants. This gives one value per participant
per condition, matching a within-subjects design. SD is the sample SD (n - 1).
"""
import argparse
import sys

import pandas as pd


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("csv", help="path to the time CSV")
    p.add_argument("--participant", default="participant_id")
    p.add_argument("--condition", default="condition", help="column holding the 1/2 flag")
    p.add_argument("--task", default="task")
    p.add_argument("--time", default="time_s")
    p.add_argument("--labels", nargs=2, default=["Non-Assisted", "Agent-Assisted"],
                   metavar=("LABEL_1", "LABEL_2"))
    p.add_argument("--out", help="optional path to save the summary as CSV")
    a = p.parse_args()

    df = pd.read_csv(a.csv)
    missing = [c for c in (a.participant, a.condition, a.task, a.time) if c not in df.columns]
    if missing:
        sys.exit(f"Missing column(s) {missing}. Found: {list(df.columns)}")

    bad = set(df[a.condition].unique()) - {1, 2}
    if bad:
        sys.exit(f"Condition flag must be 1 or 2, found: {sorted(bad)}")
    if df[a.time].isna().any():
        sys.exit("Some time values are empty; fix or remove those rows first.")

    names = {1: a.labels[0], 2: a.labels[1]}
    df["label"] = df[a.condition].map(names)

    # Overall: one mean per participant per condition, then summarise across participants
    per_participant = df.groupby([a.participant, "label"])[a.time].mean().reset_index()
    overall = per_participant.groupby("label")[a.time].agg(n="count", mean="mean", sd="std")
    overall = overall.reindex(a.labels)

    # Per task: across participants
    per_task = df.groupby([a.task, "label"])[a.time].agg(n="count", mean="mean", sd="std").reset_index()
    per_task["label"] = pd.Categorical(per_task["label"], categories=a.labels, ordered=True)
    per_task = per_task.sort_values([a.task, "label"])

    pd.options.display.float_format = "{:.2f}".format
    print("Completion time (s), participant-level means:")
    print(overall.to_string(), "\n")

    m1, m2 = overall["mean"].iloc[0], overall["mean"].iloc[1]
    print(f"Difference ({a.labels[0]} - {a.labels[1]}): {m1 - m2:.2f} s ({(m1 - m2) / m1:.1%} reduction)\n")

    print("Per task:")
    print(per_task.to_string(index=False))

    if a.out:
        overall.reset_index().to_csv(a.out, index=False)
        print(f"\nSaved overall summary to {a.out}")


if __name__ == "__main__":
    main()
