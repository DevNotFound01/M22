// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildLadderSearchResultPacket : IMessage<GCGuildLadderSearchResultPacket>
    {
        private static readonly MessageParser<GCGuildLadderSearchResultPacket> _parser = new MessageParser<GCGuildLadderSearchResultPacket>(() => new GCGuildLadderSearchResultPacket());
        
        public static MessageParser<GCGuildLadderSearchResultPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildLadderSearchResultPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TGuildLadderInfo ladder_;
        public TGuildLadderInfo Ladder
        {
            get { return ladder_; }
            set { ladder_ = value; }
        }

        private uint rank_;
        public uint Rank
        {
            get { return rank_; }
            set { rank_ = value; }
        }

        public GCGuildLadderSearchResultPacket Clone() { return new GCGuildLadderSearchResultPacket(this); }

        public GCGuildLadderSearchResultPacket(GCGuildLadderSearchResultPacket other) : this()
        {
            ladder_ = other.ladder_;
            rank_ = other.rank_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildLadderSearchResultPacket); }
        
        public bool Equals(GCGuildLadderSearchResultPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildLadderSearchResultPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
