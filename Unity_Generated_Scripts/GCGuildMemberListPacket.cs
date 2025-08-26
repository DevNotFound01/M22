// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildMemberListPacket : IMessage<GCGuildMemberListPacket>
    {
        private static readonly MessageParser<GCGuildMemberListPacket> _parser = new MessageParser<GCGuildMemberListPacket>(() => new GCGuildMemberListPacket());
        
        public static MessageParser<GCGuildMemberListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildMemberListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TGuildMemberInfo> members_ = new Google.Protobuf.Collections.RepeatedField<TGuildMemberInfo>();
        public Google.Protobuf.Collections.RepeatedField<TGuildMemberInfo> Members { get { return members_; } }

        public GCGuildMemberListPacket Clone() { return new GCGuildMemberListPacket(this); }

        public GCGuildMemberListPacket(GCGuildMemberListPacket other) : this()
        {
            members_.Add(other.members_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildMemberListPacket); }
        
        public bool Equals(GCGuildMemberListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildMemberListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
