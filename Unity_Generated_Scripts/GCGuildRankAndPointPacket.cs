// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildRankAndPointPacket : IMessage<GCGuildRankAndPointPacket>
    {
        private static readonly MessageParser<GCGuildRankAndPointPacket> _parser = new MessageParser<GCGuildRankAndPointPacket>(() => new GCGuildRankAndPointPacket());
        
        public static MessageParser<GCGuildRankAndPointPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildRankAndPointPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int point_;
        public int Point
        {
            get { return point_; }
            set { point_ = value; }
        }

        private uint rank_;
        public uint Rank
        {
            get { return rank_; }
            set { rank_ = value; }
        }

        public GCGuildRankAndPointPacket Clone() { return new GCGuildRankAndPointPacket(this); }

        public GCGuildRankAndPointPacket(GCGuildRankAndPointPacket other) : this()
        {
            point_ = other.point_;
            rank_ = other.rank_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildRankAndPointPacket); }
        
        public bool Equals(GCGuildRankAndPointPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildRankAndPointPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
