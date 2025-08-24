// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildLadderListPacket : IMessage<GCGuildLadderListPacket>
    {
        private static readonly MessageParser<GCGuildLadderListPacket> _parser = new MessageParser<GCGuildLadderListPacket>(() => new GCGuildLadderListPacket());
        
        public static MessageParser<GCGuildLadderListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildLadderListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TGuildLadderInfo> ladders_ = new Google.Protobuf.Collections.RepeatedField<TGuildLadderInfo>();
        public Google.Protobuf.Collections.RepeatedField<TGuildLadderInfo> Ladders { get { return ladders_; } }

        private uint page_number_;
        public uint PageNumber
        {
            get { return page_number_; }
            set { page_number_ = value; }
        }

        private uint total_pages_;
        public uint TotalPages
        {
            get { return total_pages_; }
            set { total_pages_ = value; }
        }

        public GCGuildLadderListPacket Clone() { return new GCGuildLadderListPacket(this); }

        public GCGuildLadderListPacket(GCGuildLadderListPacket other) : this()
        {
            ladders_.Add(other.ladders_);
            page_number_ = other.page_number_;
            total_pages_ = other.total_pages_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildLadderListPacket); }
        
        public bool Equals(GCGuildLadderListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildLadderListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
