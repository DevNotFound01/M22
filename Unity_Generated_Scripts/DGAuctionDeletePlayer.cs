// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGAuctionDeletePlayer : IMessage<DGAuctionDeletePlayer>
    {
        private static readonly MessageParser<DGAuctionDeletePlayer> _parser = new MessageParser<DGAuctionDeletePlayer>(() => new DGAuctionDeletePlayer());
        
        public static MessageParser<DGAuctionDeletePlayer> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGAuctionDeletePlayer() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public DGAuctionDeletePlayer Clone() { return new DGAuctionDeletePlayer(this); }

        public DGAuctionDeletePlayer(DGAuctionDeletePlayer other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as DGAuctionDeletePlayer); }
        
        public bool Equals(DGAuctionDeletePlayer other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGAuctionDeletePlayer other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
