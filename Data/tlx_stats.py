"""Mean NASA-TLX scores by condition.

Input CSV (one row per participant per condition):
    participant_id,condition,mental,physical,temporal,performance,effort,frustration
    P01,1,4,2,4,3,4,4
    P01,2,2,2,2,2,2,1
    ...
`condition` is the flag: 1 or 2.

Usage:
    python tlx_stats.py tlx.csv
    python tlx_stats.py tlx.csv --labels "Non-assisted" "AI-assisted" --out tlx_summary.csv

Data is compiled into CSV from Google Forms
"""
import argparse
import sys

import pandas as pd


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("csv", help="path to the TLX CSV")
    p.add_argument("--participant", default="participant_id")
    p.add_argument("--condition", default="condition", help="column holding the 1/2 flag")
    p.add_argument("--dims", nargs="+",
                   default=["mental", "physical", "temporal", "performance", "effort", "frustration"],
                   help="dimension columns to include in the overall score")
    p.add_argument("--labels", nargs=2, default=["Non-Assisted", "Agent-Assisted"],
                   metavar=("LABEL_1", "LABEL_2"))
    p.add_argument("--out", help="optional path to save the per-dimension summary as CSV")
    a = p.parse_args()

    df = pd.read_csv(a.csv)
    missing = [c for c in [a.participant, a.condition, *a.dims] if c not in df.columns]
    if missing:
        sys.exit(f"Missing column(s) {missing}. Found: {list(df.columns)}")

    bad = set(df[a.condition].unique()) - {1, 2}
    if bad:
        sys.exit(f"Condition flag must be 1 or 2, found: {sorted(bad)}")
    if df[a.dims].isna().any().any():
        sys.exit("Some ratings are empty; fix or remove those rows first.")

    df["label"] = df[a.condition].map({1: a.labels[0], 2: a.labels[1]})
    df["overall_tlx"] = df[a.dims].mean(axis=1)

    cols = [*a.dims, "overall_tlx"]
    mean = df.groupby("label")[cols].mean().reindex(a.labels).T
    sd = df.groupby("label")[cols].std().reindex(a.labels).T
    n = df.groupby("label")[a.participant].nunique().reindex(a.labels)

    summary = pd.concat({"mean": mean, "sd": sd}, axis=1)
    summary.index.name = "dimension"

    pd.options.display.float_format = "{:.2f}".format
    print("Participants per condition:", ", ".join(f"{k}: {v}" for k, v in n.items()), "\n")
    print("NASA-TLX ratings (mean and sample SD):")
    print(summary.to_string(), "\n")

    o1, o2 = mean.loc["overall_tlx"].iloc[0], mean.loc["overall_tlx"].iloc[1]
    print(f"Mean overall TLX: {a.labels[0]} = {o1:.2f}, {a.labels[1]} = {o2:.2f}, difference = {o1 - o2:.2f}")

    if a.out:
        summary.to_csv(a.out)
        print(f"\nSaved summary to {a.out}")


if __name__ == "__main__":
    main()
